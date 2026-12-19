using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IAuthorService
{
    Task<ApiResponse<List<AuthorDto>>> GetAllAsync(AuthorFilter filter);
    Task<ApiResponse<AuthorDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateAuthorDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateAuthorDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
