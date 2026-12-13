using System.Security.Claims;
using System.Text;
using BookBorrow.Model.Requests;
using BookBorrow.Model.Responses;
using BookBorrow.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BookBorrow.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService, IConfiguration configuration, IWebHostEnvironment environment, ILogger<AuthController> logger) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("register")]
    public async Task<LoginResponse> Register([FromBody] RegisterRequest request) => CreateLoginResponse(await authService.RegisterAsync(request));

    [HttpPost("login")]
    public async Task<LoginResponse> Login([FromBody] LoginRequest request) => CreateLoginResponse(await authService.LoginAsync(request));

    [Authorize]
    [HttpGet("me")]
    public Task<UserResponse> Me() => authService.GetUserAsync(CurrentUserId);

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var expiresAt = DateTimeOffset.FromUnixTimeSeconds(long.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Exp)!)).UtcDateTime;
        await authService.RevokeTokenAsync(CurrentUserId, User.FindFirstValue(JwtRegisteredClaimNames.Jti)!, expiresAt);
        return NoContent();
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        await authService.ChangePasswordAsync(CurrentUserId, request);
        return NoContent();
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        var resetToken = await authService.CreatePasswordResetTokenAsync(request.Email);
        if (resetToken != null && environment.IsDevelopment())
        {
            logger.LogInformation("Kod za reset lozinke za {Email}: {Token}", request.Email, resetToken);
        }
        return NoContent();
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        await authService.ResetPasswordAsync(request);
        return NoContent();
    }

    private LoginResponse CreateLoginResponse(UserResponse user)
    {
        var expiresAt = DateTime.UtcNow.AddHours(8);
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = configuration["Jwt:Issuer"],
            Audience = configuration["Jwt:Audience"],
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)),
                SecurityAlgorithms.HmacSha256),
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = user.Id.ToString(),
                [JwtRegisteredClaimNames.UniqueName] = user.Username,
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString(),
                ["role"] = user.Roles,
            },
        });

        return new LoginResponse { Token = token, ExpiresAt = expiresAt, User = user };
    }
}
