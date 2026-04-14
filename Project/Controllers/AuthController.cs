using Microsoft.AspNetCore.Mvc;
using Project.Application.DTOs.Auth;
using Project.Application.Interfaces;
using Project.Domain.Common;

namespace Project.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterAsync([FromBody] RegisterDto model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<AuthResponseDto>.Failure("Invalid payload", 400, ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

        var result = await _authService.RegisterAsync(model);

        if (!result.IsAuthenticated)
            return BadRequest(ApiResponse<AuthResponseDto>.Failure(result.Message));

        return Ok(ApiResponse<AuthResponseDto>.Success(result, "User registered successfully", 201));
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync([FromBody] LoginDto model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<AuthResponseDto>.Failure("Invalid payload", 400, ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));

        var guestSessionId = Request.Headers["X-Guest-Session-Id"].ToString();
        var result = await _authService.LoginAsync(model, guestSessionId);

        if (!result.IsAuthenticated)
            return BadRequest(ApiResponse<AuthResponseDto>.Failure(result.Message));

        return Ok(ApiResponse<AuthResponseDto>.Success(result, "Logged in successfully"));
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshTokenAsync([FromBody] RevokeTokenDto model) // Reusing the DTO struct for token property
    {
        var result = await _authService.RefreshTokenAsync(model.Token);

        if (!result.IsAuthenticated)
            return BadRequest(ApiResponse<AuthResponseDto>.Failure(result.Message));

        return Ok(ApiResponse<AuthResponseDto>.Success(result, "Token refreshed"));
    }

    [HttpPost("revoke-token")]
    public async Task<IActionResult> RevokeTokenAsync([FromBody] RevokeTokenDto model)
    {
        var result = await _authService.RevokeTokenAsync(model.Token);

        if (!result)
            return BadRequest(ApiResponse<bool>.Failure("Token is invalid or already revoked"));

        return Ok(ApiResponse<bool>.Success(true, "Token revoked successfully"));
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPasswordAsync([FromBody] ForgotPasswordDto model)
    {
        await _authService.ForgotPasswordAsync(model);
        return Ok(ApiResponse<bool>.Success(true, "If the email is valid, a password reset link has been sent."));
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPasswordAsync([FromBody] ResetPasswordDto model)
    {
        var result = await _authService.ResetPasswordAsync(model);

        if (!result)
            return BadRequest(ApiResponse<bool>.Failure("Failed to reset password. Invalid token or email."));

        return Ok(ApiResponse<bool>.Success(true, "Password reset successfully."));
    }

    [HttpPost("confirm-email")]
    public async Task<IActionResult> ConfirmEmailAsync([FromQuery] string userId, [FromQuery] string token)
    {
        var result = await _authService.ConfirmEmailAsync(userId, token);

        if (!result)
            return BadRequest(ApiResponse<bool>.Failure("Email confirmation failed"));

        return Ok(ApiResponse<bool>.Success(true, "Email confirmed successfully"));
    }
}
