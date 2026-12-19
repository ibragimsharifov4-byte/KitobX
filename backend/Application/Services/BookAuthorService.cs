using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class BookAuthorService(IBookAuthorRepository repository) : IBookAuthorService
{
    public async Task<ApiResponse<List<BookAuthorDto>>> GetAllAsync(BookAuthorFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<BookAuthorDto>>.Ok(data.Select(x => new BookAuthorDto { Id = x.Id, BookId = x.BookId, AuthorId = x.AuthorId, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<BookAuthorDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<BookAuthorDto>.NotFound()
            : ApiResponse<BookAuthorDto>.Ok(new BookAuthorDto { Id = x.Id, BookId = x.BookId, AuthorId = x.AuthorId, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateBookAuthorDto dto)
    {
        var entity = await repository.AddAsync(new BookAuthor { BookId = dto.BookId, AuthorId = dto.AuthorId });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateBookAuthorDto dto)
    {
        var ok = await repository.UpdateAsync(new BookAuthor { Id = id, BookId = dto.BookId, AuthorId = dto.AuthorId });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
