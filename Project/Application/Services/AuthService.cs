using Microsoft.AspNetCore.Identity;
using Project.Application.DTOs.Auth;
using Project.Application.Interfaces;
using Project.Domain.Entities;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Project.Application.Common;

namespace Project.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly ICartService _cartService;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ITokenService tokenService,
        IEmailService emailService,
        ICartService cartService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _tokenService = tokenService;
        _emailService = emailService;
        _cartService = cartService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto model)
    {
        if (await _userManager.FindByEmailAsync(model.Email) is not null)
            return new AuthResponseDto { Message = "Email is already registered!" };

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            PhoneNumber = model.PhoneNumber
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return new AuthResponseDto { Message = $"Errors: {errors}" };
        }

        if (!await _roleManager.RoleExistsAsync(RoleConstants.Customer))
            await _roleManager.CreateAsync(new IdentityRole(RoleConstants.Customer));

        await _userManager.AddToRoleAsync(user, RoleConstants.Customer);

        var jwtToken = await _tokenService.CreateTokenAsync(user);
        var refreshToken = _tokenService.GenerateRefreshToken();
        
        user.RefreshTokens.Add(refreshToken);
        await _userManager.UpdateAsync(user);

        // Send Email Confirmation
        var emailToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var confirmationLink = $"http://localhost:4200/confirm-email?uid={user.Id}&token={Uri.EscapeDataString(emailToken)}";
        var emailSent = await _emailService.SendConfirmationEmailAsync(user.Email!, confirmationLink);

        var message = emailSent 
            ? "User registered successfully" 
            : "Account created but confirmation email failed to send. Please request a new confirmation email.";

        return new AuthResponseDto
        {
            IsAuthenticated = true,
            Message = message,
            Token = jwtToken,
            ExpiresOn = DateTime.UtcNow.AddMinutes(15),
            RefreshToken = refreshToken.Token,
            RefreshTokenExpiration = refreshToken.ExpiresOn,
            Roles = new List<string> { RoleConstants.Customer }
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto model, string? guestSessionId = null)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user is null || !await _userManager.CheckPasswordAsync(user, model.Password))
            return new AuthResponseDto { Message = "Invalid email or password" };

        var jwtToken = await _tokenService.CreateTokenAsync(user);

        var activeRefreshToken = user.RefreshTokens.FirstOrDefault(t => t.IsActive);
        if (activeRefreshToken is null)
        {
            activeRefreshToken = _tokenService.GenerateRefreshToken();
            user.RefreshTokens.Add(activeRefreshToken);
            await _userManager.UpdateAsync(user);
        }

        var roles = await _userManager.GetRolesAsync(user);

        // Merge Cart if guestSessionId is provided
        if (!string.IsNullOrEmpty(guestSessionId))
        {
            await _cartService.MergeCartAsync(user.Id, guestSessionId);
        }

        return new AuthResponseDto
        {
            IsAuthenticated = true,
            Token = jwtToken,
            ExpiresOn = DateTime.UtcNow.AddMinutes(15),
            RefreshToken = activeRefreshToken.Token,
            RefreshTokenExpiration = activeRefreshToken.ExpiresOn,
            Roles = roles.ToList()
        };
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(string token)
    {
        var user = await _userManager.Users.Include(u => u.RefreshTokens)
                                            .SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token));

        if (user == null)
            return new AuthResponseDto { Message = "Invalid token" };

        var refreshToken = user.RefreshTokens.Single(x => x.Token == token);

        if (!refreshToken.IsActive)
            return new AuthResponseDto { Message = "Inactive token" };

        refreshToken.RevokedOn = DateTime.UtcNow;

        var newRefreshToken = _tokenService.GenerateRefreshToken();
        user.RefreshTokens.Add(newRefreshToken);

        await _userManager.UpdateAsync(user);
        var jwtToken = await _tokenService.CreateTokenAsync(user);
        var roles = await _userManager.GetRolesAsync(user);

        return new AuthResponseDto
        {
            IsAuthenticated = true,
            Token = jwtToken,
            ExpiresOn = DateTime.UtcNow.AddMinutes(15),
            RefreshToken = newRefreshToken.Token,
            RefreshTokenExpiration = newRefreshToken.ExpiresOn,
            Roles = roles.ToList()
        };
    }

    public async Task<bool> RevokeTokenAsync(string token)
    {
        var user = await _userManager.Users.Include(u => u.RefreshTokens)
                                            .SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token));

        if (user == null) return false;

        var refreshToken = user.RefreshTokens.Single(x => x.Token == token);

        if (!refreshToken.IsActive) return false;

        refreshToken.RevokedOn = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        return true;
    }

    public async Task<bool> ForgotPasswordAsync(ForgotPasswordDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null) return true; // Don't reveal user existence

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var resetLink = $"http://localhost:4200/reset-password?email={user.Email}&token={Uri.EscapeDataString(token)}";
        
        return await _emailService.SendPasswordResetEmailAsync(user.Email!, resetLink);
    }

    public async Task<bool> ResetPasswordAsync(ResetPasswordDto model)
    {
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null) return false;

        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
        return result.Succeeded;
    }

    public async Task<bool> ConfirmEmailAsync(string userId, string token)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;

        var result = await _userManager.ConfirmEmailAsync(user, token);
        return result.Succeeded;
    }
}
