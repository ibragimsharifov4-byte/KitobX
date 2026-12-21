using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class ReviewService(IReviewRepository repository) : IReviewService
{
    public Task<PagedResponse<ReviewDto>> PageAsync(ReviewFilter filter, PaginationFilter page, CancellationToken ct) => repository.PageAsync(filter, page, ct);

    public async Task<ApiResponse<List<ReviewDto>>> GetAllAsync(ReviewFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<ReviewDto>>.Ok(data.Select(x => new ReviewDto { Id = x.Id, BookId = x.BookId, UserId = x.UserId, Text = x.Text, Rating = x.Rating, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<ReviewDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<ReviewDto>.NotFound()
            : ApiResponse<ReviewDto>.Ok(new ReviewDto { Id = x.Id, BookId = x.BookId, UserId = x.UserId, Text = x.Text, Rating = x.Rating, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateReviewDto dto)
    {
        var entity = await repository.AddAsync(new Review { BookId = dto.BookId, UserId = dto.UserId ?? "", Text = dto.Text, Rating = dto.Rating });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateReviewDto dto)
    {
        var ok = await repository.UpdateAsync(new Review { Id = id, BookId = dto.BookId, UserId = dto.UserId ?? "", Text = dto.Text, Rating = dto.Rating });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
