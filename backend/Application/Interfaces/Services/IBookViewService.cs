using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IBookViewService
{
    Task<ApiResponse<List<BookViewDto>>> GetAllAsync(BookViewFilter filter);
    Task<ApiResponse<BookViewDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateBookViewDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateBookViewDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
