using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IUserProfileService
{
    Task<ApiResponse<List<UserProfileDto>>> GetAllAsync(UserProfileFilter filter);
    Task<ApiResponse<UserProfileDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateUserProfileDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateUserProfileDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
