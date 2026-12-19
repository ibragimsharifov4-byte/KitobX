using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface ICategoryService
{
    Task<ApiResponse<List<CategoryDto>>> GetAllAsync(CategoryFilter filter);
    Task<ApiResponse<CategoryDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateCategoryDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateCategoryDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
