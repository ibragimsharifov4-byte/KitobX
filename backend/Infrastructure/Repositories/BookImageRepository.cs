using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookImageRepository(KitobXDbContext db, CurrentUser user) : IBookImageRepository
{
    public Task<List<BookImage>> GetAllAsync(BookImageFilter filter)
    {
        var query = Visible();
        if (filter.BookListingId != null) query = query.Where(x => x.BookListingId == filter.BookListingId);
        if (!string.IsNullOrWhiteSpace(filter.Url)) query = query.Where(x => EF.Functions.ILike(x.Url, $"%{filter.Url}%"));
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    private IQueryable<BookImage> Visible() => db.BookImages.AsNoTracking().Where(x =>
        x.BookListing.Status <= ListingStatus.Reserved || x.BookListing.UserId == user.Id || user.IsAdmin);

    public Task<BookImage?> GetByIdAsync(int id) => Visible().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<BookImage?> AddAsync(BookImage entity)
    {
        var me = user.Id;
        if (!(await db.BookListings.AnyAsync(l => l.Id == entity.BookListingId && l.UserId == me))) return null;
        if (await db.BookImages.CountAsync(x => x.BookListingId == entity.BookListingId) >= 5) return null;
        db.BookImages.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(BookImage entity)
    {
        var me = user.Id;
        if (!await db.BookImages.Where(x => x.BookListing.UserId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        db.BookImages.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.BookListingId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        return await db.BookImages.Where(x => x.BookListing.UserId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
