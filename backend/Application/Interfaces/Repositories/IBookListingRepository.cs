using Application.Responses;
using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IBookListingRepository
{
    Task<PagedResponse<BookListingDto>> PageAsync(BookListingFilter filter, PaginationFilter page, CancellationToken ct);
    Task<List<BookListing>> GetAllAsync(BookListingFilter filter);
    Task<BookListing?> GetByIdAsync(int id);
    Task<BookListing> AddAsync(BookListing entity);
    Task<bool> UpdateAsync(BookListing entity);
    Task<bool> AddViewAsync(int id);
    Task<bool> DeleteAsync(int id);
}
