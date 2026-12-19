using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class UserRatingService(IUserRatingRepository repository) : IUserRatingService
{
    public async Task<ApiResponse<List<UserRatingDto>>> GetAllAsync(UserRatingFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<UserRatingDto>>.Ok(data.Select(x => new UserRatingDto { Id = x.Id, UserId = x.UserId, RaterId = x.RaterId, Score = x.Score, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<UserRatingDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<UserRatingDto>.NotFound()
            : ApiResponse<UserRatingDto>.Ok(new UserRatingDto { Id = x.Id, UserId = x.UserId, RaterId = x.RaterId, Score = x.Score, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateUserRatingDto dto)
    {
        var entity = await repository.AddAsync(new UserRating { UserId = dto.UserId, RaterId = dto.RaterId ?? "", Score = dto.Score });
        return entity == null
            ? ApiResponse<int>.Fail(403, "Forbidden")
            : ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateUserRatingDto dto)
    {
        var ok = await repository.UpdateAsync(new UserRating { Id = id, UserId = dto.UserId, RaterId = dto.RaterId ?? "", Score = dto.Score });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
