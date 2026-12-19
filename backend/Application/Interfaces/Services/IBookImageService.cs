using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IBookImageService
{
    Task<ApiResponse<List<BookImageDto>>> GetAllAsync(BookImageFilter filter);
    Task<ApiResponse<BookImageDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateBookImageDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateBookImageDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
