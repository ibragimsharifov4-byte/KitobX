using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class BookListingService(IBookListingRepository repository) : IBookListingService
{
    public Task<PagedResponse<BookListingDto>> PageAsync(BookListingFilter filter, PaginationFilter page, CancellationToken ct) => repository.PageAsync(filter, page, ct);

    public async Task<ApiResponse<List<BookListingDto>>> GetAllAsync(BookListingFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<BookListingDto>>.Ok(data.Select(x => new BookListingDto { Id = x.Id, BookId = x.BookId, UserId = x.UserId, Price = x.Price, City = x.City, District = x.District, Phone = x.Phone, WhatsApp = x.WhatsApp, Condition = x.Condition, Type = x.Type, Status = x.Status, ViewsCount = x.ViewsCount, LikesCount = x.LikesCount, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<BookListingDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<BookListingDto>.NotFound()
            : ApiResponse<BookListingDto>.Ok(new BookListingDto { Id = x.Id, BookId = x.BookId, UserId = x.UserId, Price = x.Price, City = x.City, District = x.District, Phone = x.Phone, WhatsApp = x.WhatsApp, Condition = x.Condition, Type = x.Type, Status = x.Status, ViewsCount = x.ViewsCount, LikesCount = x.LikesCount, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateBookListingDto dto)
    {
        var entity = await repository.AddAsync(new BookListing { BookId = dto.BookId, UserId = dto.UserId ?? "", Price = dto.Price, City = dto.City, District = dto.District, Phone = dto.Phone, WhatsApp = dto.WhatsApp, Condition = dto.Condition, Type = dto.Type, Status = dto.Status });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateBookListingDto dto)
    {
        var ok = await repository.UpdateAsync(new BookListing { Id = id, BookId = dto.BookId, UserId = dto.UserId ?? "", Price = dto.Price, City = dto.City, District = dto.District, Phone = dto.Phone, WhatsApp = dto.WhatsApp, Condition = dto.Condition, Type = dto.Type, Status = dto.Status });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> AddViewAsync(int id)
    {
        var ok = await repository.AddViewAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
