using Microsoft.AspNetCore.RateLimiting;
using WebApi.Services;
using Application.DTOs;
using Application.Interfaces.Services;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Asp.Versioning.ApiVersion("1.0")]
[Route("api/v1/[controller]")]
[Route("api/[controller]")]
public class AuthController(IAuthService service, PasswordMail mail) : ControllerBase
{
    [EnableRateLimiting("registration")]
    [HttpPost("register")]
    public Task<ApiResponse<string>> Register(RegisterDto dto) => service.RegisterAsync(dto);

    [EnableRateLimiting("login")]
    [HttpPost("login")]
    public async Task<ApiResponse<string>> Login(LoginDto dto)
    {
        var result = await service.LoginAsync(dto);
        if (result.Data == null || Request.Headers["X-KitobX"] != "browser") return result;
        var jwt = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().ReadJwtToken(result.Data);
        Response.Cookies.Append("kitobx-session", result.Data, new CookieOptions {
            Path = "/api", HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Strict, Expires = jwt.ValidTo
        });
        var id = jwt.Claims.First(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier).Value;
        return ApiResponse<string>.Ok("session:" + id + ":" + new DateTimeOffset(jwt.ValidTo).ToUnixTimeMilliseconds());
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        if (Request.Headers["X-KitobX"] != "browser") return Forbid();
        Response.Cookies.Delete("kitobx-session", new CookieOptions { Path = "/api", Secure = Request.IsHttps });
        return NoContent();
    }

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
