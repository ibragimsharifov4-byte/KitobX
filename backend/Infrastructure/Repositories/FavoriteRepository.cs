using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class FavoriteRepository(KitobXDbContext db, CurrentUser user) : IFavoriteRepository
{
    public Task<List<Favorite>> GetAllAsync(FavoriteFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.Favorites.AsNoTracking().Where(x => admin || x.UserId == me);
        if (filter.UserId != null) query = query.Where(x => x.UserId == filter.UserId);
        if (filter.BookListingId != null) query = query.Where(x => x.BookListingId == filter.BookListingId);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Favorite?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.Favorites.AsNoTracking().Where(x => admin || x.UserId == me).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Favorite> AddAsync(Favorite entity)
    {
        entity.UserId = user.Id;
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(25, {entity.BookListingId})");
        var previous = await db.Favorites.FirstOrDefaultAsync(x => x.UserId == entity.UserId && x.BookListingId == entity.BookListingId);
        if (previous != null) return previous;
        db.Favorites.Add(entity);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Favorite entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.Favorites.Where(x => admin || x.UserId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        db.Favorites.Update(entity);
        db.Entry(entity).Property(x => x.BookListingId).IsModified = false;
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.UserId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.Favorites.Where(x => admin || x.UserId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
