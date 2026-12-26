using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IAuthService
{
    Task<ApiResponse<string>> RegisterAsync(RegisterDto dto);
    Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordDto dto);
    Task<string?> StartRefreshAsync(string jwt);
    Task<ApiResponse<string>> RefreshAsync(string? cookie, bool revoke);
    Task<ApiResponse<bool>> ConfirmEmailAsync(string id, string code);
    Task<ApiResponse<string>> LoginAsync(LoginDto dto);
}
