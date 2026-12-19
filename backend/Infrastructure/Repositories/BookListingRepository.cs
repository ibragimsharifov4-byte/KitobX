using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookListingRepository(KitobXDbContext db, CurrentUser user) : IBookListingRepository
{
    public Task<List<BookListing>> GetAllAsync(BookListingFilter filter)
    {
        var query = db.BookListings.AsNoTracking();
        if (filter.BookId != null) query = query.Where(x => x.BookId == filter.BookId);
        if (filter.UserId != null) query = query.Where(x => x.UserId == filter.UserId);
        if (filter.MinPrice != null) query = query.Where(x => x.Price >= filter.MinPrice);
        if (filter.MaxPrice != null) query = query.Where(x => x.Price <= filter.MaxPrice);
        if (!string.IsNullOrWhiteSpace(filter.City)) query = query.Where(x => EF.Functions.ILike(x.City, $"%{filter.City}%"));
        if (filter.Condition != null) query = query.Where(x => x.Condition == filter.Condition);
        if (filter.Type != null) query = query.Where(x => x.Type == filter.Type || (x.Type == ListingType.SaleAndExchange && filter.Type != ListingType.Free));
        if (filter.Status != null) query = query.Where(x => x.Status == filter.Status);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<BookListing?> GetByIdAsync(int id)
    {
        var entity = await db.BookListings.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (entity != null) entity.LikesCount = await db.BookLikes.CountAsync(x => x.BookId == entity.BookId);
        return entity;
    }

    public async Task<BookListing> AddAsync(BookListing entity)
    {
        if (!user.IsAdmin || entity.UserId == "") entity.UserId = user.Id;
        entity.Status = ListingStatus.Active;
        var title = await db.Books.Where(b => b.Id == entity.BookId).Select(b => b.Title).SingleAsync();
        var readers = await db.Wishes.Where(w => w.UserId != entity.UserId && title.ToLower().Contains(w.Title.ToLower()))
            .Select(w => w.UserId).Distinct().ToListAsync();
        foreach (var reader in readers)
            db.Notifications.Add(new Notification { UserId = reader, Text = $"Книга из списка желаний в продаже или обмене · {title} · {entity.City}" });
        db.BookListings.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(BookListing entity)
    {
        var me = user.Id;
        if (!await db.BookListings.Where(x => x.UserId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(21, {entity.Id})");
        if (entity.Status is not (ListingStatus.Active or ListingStatus.Reserved or ListingStatus.Closed) ||
            await db.Handovers.AnyAsync(h => h.ListingId == entity.Id)) return false;
        db.BookListings.Update(entity);
        db.Entry(entity).Property(x => x.BookId).IsModified = false;
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.UserId).IsModified = false;
        db.Entry(entity).Property(x => x.ViewsCount).IsModified = false;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return true;
    }

    public async Task<bool> AddViewAsync(int id) =>
        await db.BookListings.Where(x => x.Id == id).ExecuteUpdateAsync(s => s.SetProperty(x => x.ViewsCount, x => x.ViewsCount + 1)) > 0;

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(21, {id})");
        if (await db.Handovers.AnyAsync(x => x.ListingId == id && x.ConfirmedAt == null)) return false;
        var count = await db.BookListings.Where(x => x.UserId == me && x.Id == id).ExecuteDeleteAsync();
        await tx.CommitAsync();
        return count > 0;
    }
}
