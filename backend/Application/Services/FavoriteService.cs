using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class FavoriteService(IFavoriteRepository repository) : IFavoriteService
{
    public async Task<ApiResponse<List<FavoriteDto>>> GetAllAsync(FavoriteFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<FavoriteDto>>.Ok(data.Select(x => new FavoriteDto { Id = x.Id, UserId = x.UserId, BookListingId = x.BookListingId, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<FavoriteDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<FavoriteDto>.NotFound()
            : ApiResponse<FavoriteDto>.Ok(new FavoriteDto { Id = x.Id, UserId = x.UserId, BookListingId = x.BookListingId, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateFavoriteDto dto)
    {
        var entity = await repository.AddAsync(new Favorite { UserId = dto.UserId ?? "", BookListingId = dto.BookListingId });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateFavoriteDto dto)
    {
        var ok = await repository.UpdateAsync(new Favorite { Id = id, UserId = dto.UserId ?? "", BookListingId = dto.BookListingId });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
