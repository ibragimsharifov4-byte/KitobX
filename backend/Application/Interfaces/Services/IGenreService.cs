using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IGenreService
{
    Task<ApiResponse<List<GenreDto>>> GetAllAsync(GenreFilter filter);
    Task<ApiResponse<GenreDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateGenreDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateGenreDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
