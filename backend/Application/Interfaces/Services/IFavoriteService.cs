using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IFavoriteService
{
    Task<ApiResponse<List<FavoriteDto>>> GetAllAsync(FavoriteFilter filter);
    Task<ApiResponse<FavoriteDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateFavoriteDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateFavoriteDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
