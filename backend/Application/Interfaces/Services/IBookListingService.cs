using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IBookListingService
{
    Task<PagedResponse<BookListingDto>> PageAsync(BookListingFilter filter, PaginationFilter page, CancellationToken ct);
    Task<ApiResponse<List<BookListingDto>>> GetAllAsync(BookListingFilter filter);
    Task<ApiResponse<BookListingDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateBookListingDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateBookListingDto dto);
    Task<ApiResponse<bool>> AddViewAsync(int id);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
