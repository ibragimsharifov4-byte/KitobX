using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class BookLikeService(IBookLikeRepository repository) : IBookLikeService
{
    public async Task<ApiResponse<List<BookLikeDto>>> GetAllAsync(BookLikeFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<BookLikeDto>>.Ok(data.Select(x => new BookLikeDto { Id = x.Id, UserId = x.UserId, BookId = x.BookId, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<BookLikeDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<BookLikeDto>.NotFound()
            : ApiResponse<BookLikeDto>.Ok(new BookLikeDto { Id = x.Id, UserId = x.UserId, BookId = x.BookId, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateBookLikeDto dto)
    {
        var entity = await repository.AddAsync(new BookLike { UserId = dto.UserId ?? "", BookId = dto.BookId });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateBookLikeDto dto)
    {
        var ok = await repository.UpdateAsync(new BookLike { Id = id, UserId = dto.UserId ?? "", BookId = dto.BookId });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
