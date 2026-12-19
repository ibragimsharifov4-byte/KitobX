using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IUserBanService
{
    Task<ApiResponse<List<UserBanDto>>> GetAllAsync(UserBanFilter filter);
    Task<ApiResponse<UserBanDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateUserBanDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateUserBanDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
