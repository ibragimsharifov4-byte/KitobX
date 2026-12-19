using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IAuthService
{
    Task<ApiResponse<string>> RegisterAsync(RegisterDto dto);
    Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordDto dto);
    Task<ApiResponse<string>> LoginAsync(LoginDto dto);
}
