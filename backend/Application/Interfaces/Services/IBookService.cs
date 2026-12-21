using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IBookService
{
    Task<ApiResponse<List<string>>> Languages(CancellationToken ct);
    Task<PagedResponse<BookDto>> PageAsync(BookFilter filter, PaginationFilter page, CancellationToken ct);
    Task<ApiResponse<List<BookDto>>> GetAllAsync(BookFilter filter);
    Task<ApiResponse<BookDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateBookDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateBookDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
