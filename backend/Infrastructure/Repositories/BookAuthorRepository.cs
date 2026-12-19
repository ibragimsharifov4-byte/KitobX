using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookAuthorRepository(KitobXDbContext db) : IBookAuthorRepository
{
    public Task<List<BookAuthor>> GetAllAsync(BookAuthorFilter filter)
    {
        var query = db.BookAuthors.AsNoTracking();
        if (filter.BookId != null) query = query.Where(x => x.BookId == filter.BookId);
        if (filter.AuthorId != null) query = query.Where(x => x.AuthorId == filter.AuthorId);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<BookAuthor?> GetByIdAsync(int id) => db.BookAuthors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<BookAuthor> AddAsync(BookAuthor entity)
    {
        db.BookAuthors.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(BookAuthor entity)
    {
        if (!await db.BookAuthors.AnyAsync(x => x.Id == entity.Id)) return false;
        db.BookAuthors.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id) => await db.BookAuthors.Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
}
