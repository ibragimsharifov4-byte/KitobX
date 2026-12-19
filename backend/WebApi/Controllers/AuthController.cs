using Microsoft.AspNetCore.RateLimiting;
using WebApi.Services;
using Application.DTOs;
using Application.Interfaces.Services;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService service, PasswordMail mail) : ControllerBase
{
    [HttpPost("register")]
    public Task<ApiResponse<string>> Register(RegisterDto dto) => service.RegisterAsync(dto);

    [HttpPost("login")]
    public Task<ApiResponse<string>> Login(LoginDto dto) => service.LoginAsync(dto);

    [HttpGet("options")]
    public object Options() => ApiResponse<object>.Ok(new { Recovery = mail.Ready });

    [EnableRateLimiting("recovery")]
    [HttpPost("forgot-password")]
    public ApiResponse<bool> Forgot(ForgotPasswordDto dto) =>
        mail.Ready && mail.Enqueue(dto.Email) ? ApiResponse<bool>.Ok(true)
            : ApiResponse<bool>.Fail(503, "Отправка писем временно недоступна.");

    [EnableRateLimiting("recovery")]
    [HttpPost("reset-password")]
    public Task<ApiResponse<bool>> Reset(ResetPasswordDto dto) => service.ResetPasswordAsync(dto);
}
