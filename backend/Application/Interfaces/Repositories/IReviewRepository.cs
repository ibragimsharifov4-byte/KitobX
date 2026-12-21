using Application.Responses;
using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IReviewRepository
{
    Task<PagedResponse<ReviewDto>> PageAsync(ReviewFilter filter, PaginationFilter page, CancellationToken ct);
    Task<List<Review>> GetAllAsync(ReviewFilter filter);
    Task<Review?> GetByIdAsync(int id);
    Task<Review> AddAsync(Review entity);
    Task<bool> UpdateAsync(Review entity);
    Task<bool> DeleteAsync(int id);
}
