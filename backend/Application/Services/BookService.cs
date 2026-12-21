using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class BookService(IBookRepository repository) : IBookService
{
    public Task<ApiResponse<List<string>>> Languages(CancellationToken ct) => repository.Languages(ct);
    public Task<PagedResponse<BookDto>> PageAsync(BookFilter filter, PaginationFilter page, CancellationToken ct) => repository.PageAsync(filter, page, ct);

    public async Task<ApiResponse<List<BookDto>>> GetAllAsync(BookFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<BookDto>>.Ok(data.Select(x => new BookDto { Id = x.Id, Title = x.Title, AuthorName = x.AuthorName, Description = x.Description, Isbn = x.Isbn, Language = x.Language, Year = x.Year, CategoryId = x.CategoryId, GenreId = x.GenreId, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<BookDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<BookDto>.NotFound()
            : ApiResponse<BookDto>.Ok(new BookDto { Id = x.Id, Title = x.Title, AuthorName = x.AuthorName, Description = x.Description, Isbn = x.Isbn, Language = x.Language, Year = x.Year, CategoryId = x.CategoryId, GenreId = x.GenreId, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateBookDto dto)
    {
        var entity = await repository.AddAsync(new Book { Title = dto.Title, AuthorName = dto.AuthorName, Description = dto.Description, Isbn = dto.Isbn, Language = dto.Language, Year = dto.Year, CategoryId = dto.CategoryId, GenreId = dto.GenreId });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateBookDto dto)
    {
        var ok = await repository.UpdateAsync(new Book { Id = id, Title = dto.Title, AuthorName = dto.AuthorName, Description = dto.Description, Isbn = dto.Isbn, Language = dto.Language, Year = dto.Year, CategoryId = dto.CategoryId, GenreId = dto.GenreId });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
