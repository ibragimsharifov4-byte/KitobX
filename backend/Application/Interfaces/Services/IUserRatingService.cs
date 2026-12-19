using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IUserRatingService
{
    Task<ApiResponse<List<UserRatingDto>>> GetAllAsync(UserRatingFilter filter);
    Task<ApiResponse<UserRatingDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateUserRatingDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateUserRatingDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
