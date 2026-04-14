using Project.Application.DTOs.Auth;
using Project.Domain.Entities;
using System.Security.Claims;

namespace Project.Application.Interfaces;

public interface ITokenService
{
    Task<string> CreateTokenAsync(ApplicationUser user);
    RefreshToken GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto model);
    Task<AuthResponseDto> LoginAsync(LoginDto model, string? guestSessionId = null);
    Task<AuthResponseDto> RefreshTokenAsync(string token);
    Task<bool> RevokeTokenAsync(string token);
    Task<bool> ForgotPasswordAsync(ForgotPasswordDto model);
    Task<bool> ResetPasswordAsync(ResetPasswordDto model);
    Task<bool> ConfirmEmailAsync(string userId, string token);
}
