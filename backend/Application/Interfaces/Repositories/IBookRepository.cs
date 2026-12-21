using Application.Responses;
using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IBookRepository
{
    Task<ApiResponse<List<string>>> Languages(CancellationToken ct);
    Task<PagedResponse<BookDto>> PageAsync(BookFilter filter, PaginationFilter page, CancellationToken ct);
    Task<List<Book>> GetAllAsync(BookFilter filter);
    Task<Book?> GetByIdAsync(int id);
    Task<Book> AddAsync(Book entity);
    Task<bool> UpdateAsync(Book entity);
    Task<bool> DeleteAsync(int id);
}
