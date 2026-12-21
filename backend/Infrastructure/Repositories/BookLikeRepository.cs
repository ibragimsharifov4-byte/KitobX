using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookLikeRepository(KitobXDbContext db, CurrentUser user) : IBookLikeRepository
{
    public Task<List<BookLike>> GetAllAsync(BookLikeFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.BookLikes.AsNoTracking().Where(x => admin || x.UserId == me);
        if (filter.UserId != null) query = query.Where(x => x.UserId == filter.UserId);
        if (filter.BookId != null) query = query.Where(x => x.BookId == filter.BookId);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<BookLike?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.BookLikes.AsNoTracking().Where(x => admin || x.UserId == me).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<BookLike> AddAsync(BookLike entity)
    {
        entity.UserId = user.Id;
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(24, {entity.BookId})");
        var previous = await db.BookLikes.FirstOrDefaultAsync(x => x.UserId == entity.UserId && x.BookId == entity.BookId);
        if (previous != null) return previous;
        var owners = await db.BookListings.Where(l => l.BookId == entity.BookId && l.UserId != entity.UserId)
            .Select(l => new { l.UserId, l.Book.Title }).Distinct().ToListAsync();
        foreach (var owner in owners)
            db.Notifications.Add(new Notification { UserId = owner.UserId, Text = $"Читателю понравилась книга «{owner.Title}»" });
        db.BookLikes.Add(entity);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(BookLike entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.BookLikes.Where(x => admin || x.UserId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        db.BookLikes.Update(entity);
        db.Entry(entity).Property(x => x.BookId).IsModified = false;
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.UserId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.BookLikes.Where(x => admin || x.UserId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
