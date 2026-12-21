using Application.Responses;
using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookRepository(KitobXDbContext db) : IBookRepository
{
    public async Task<ApiResponse<List<string>>> Languages(CancellationToken ct) => ApiResponse<List<string>>.Ok(await db.Books.Select(b => b.Language).Distinct().OrderBy(x => x).ToListAsync(ct));
    private IQueryable<Book> Query(BookFilter filter)
    {
        var query = db.Books.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Title)) query = query.Where(x => EF.Functions.ILike(x.Title, $"%{filter.Title}%"));
        if (!string.IsNullOrWhiteSpace(filter.Description)) query = query.Where(x => EF.Functions.ILike(x.Description, $"%{filter.Description}%"));
        if (!string.IsNullOrWhiteSpace(filter.Isbn)) query = query.Where(x => EF.Functions.ILike(x.Isbn, $"%{filter.Isbn}%"));
        if (!string.IsNullOrWhiteSpace(filter.Language)) query = query.Where(x => EF.Functions.ILike(x.Language, $"%{filter.Language}%"));
        if (filter.CategoryId != null) query = query.Where(x => x.CategoryId == filter.CategoryId);
        if (filter.GenreId != null) query = query.Where(x => x.GenreId == filter.GenreId);
        return query;
    }

    public Task<PagedResponse<BookDto>> PageAsync(BookFilter filter, PaginationFilter page, CancellationToken ct)
    {
        var query = Query(filter);
        return query.OrderByDescending(x => x.Id).Select(x => new BookDto { Id = x.Id,
            Title = x.Title,
            AuthorName = x.AuthorName,
            Description = x.Description,
            Isbn = x.Isbn,
            Language = x.Language,
            Year = x.Year,
            CategoryId = x.CategoryId,
            GenreId = x.GenreId,
            CreatedAt = x.CreatedAt }).PageAsync(page, ct);
    }

    public Task<List<Book>> GetAllAsync(BookFilter filter)
    {
        return Query(filter).OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Book?> GetByIdAsync(int id) => db.Books.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Book> AddAsync(Book entity)
    {
        db.Books.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Book entity)
    {
        if (!await db.Books.AnyAsync(x => x.Id == entity.Id)) return false;
        db.Books.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id) => await db.Books.Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
}
