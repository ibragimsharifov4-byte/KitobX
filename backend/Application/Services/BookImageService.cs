using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class BookImageService(IBookImageRepository repository) : IBookImageService
{
    public async Task<ApiResponse<List<BookImageDto>>> GetAllAsync(BookImageFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<BookImageDto>>.Ok(data.Select(x => new BookImageDto { Id = x.Id, BookListingId = x.BookListingId, Url = x.Url, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<BookImageDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<BookImageDto>.NotFound()
            : ApiResponse<BookImageDto>.Ok(new BookImageDto { Id = x.Id, BookListingId = x.BookListingId, Url = x.Url, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateBookImageDto dto)
    {
        var entity = await repository.AddAsync(new BookImage { BookListingId = dto.BookListingId, Url = dto.Url });
        return entity == null
            ? ApiResponse<int>.Fail(403, "Forbidden")
            : ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateBookImageDto dto)
    {
        var ok = await repository.UpdateAsync(new BookImage { Id = id, BookListingId = dto.BookListingId, Url = dto.Url });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
