using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class BookViewService(IBookViewRepository repository) : IBookViewService
{
    public async Task<ApiResponse<List<BookViewDto>>> GetAllAsync(BookViewFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<BookViewDto>>.Ok(data.Select(x => new BookViewDto { Id = x.Id, BookId = x.BookId, UserId = x.UserId, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<BookViewDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<BookViewDto>.NotFound()
            : ApiResponse<BookViewDto>.Ok(new BookViewDto { Id = x.Id, BookId = x.BookId, UserId = x.UserId, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateBookViewDto dto)
    {
        var entity = await repository.AddAsync(new BookView { BookId = dto.BookId, UserId = dto.UserId ?? "" });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateBookViewDto dto)
    {
        var ok = await repository.UpdateAsync(new BookView { Id = id, BookId = dto.BookId, UserId = dto.UserId ?? "" });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
