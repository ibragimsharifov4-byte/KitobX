using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IReviewService
{
    Task<PagedResponse<ReviewDto>> PageAsync(ReviewFilter filter, PaginationFilter page, CancellationToken ct);
    Task<ApiResponse<List<ReviewDto>>> GetAllAsync(ReviewFilter filter);
    Task<ApiResponse<ReviewDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateReviewDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateReviewDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
