using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PromotionRepository(KitobXDbContext db, CurrentUser user) : IPromotionRepository
{
    public Task<List<Promotion>> GetAllAsync(PromotionFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.Promotions.AsNoTracking().Where(x => admin || x.BookListing.UserId == me);
        if (filter.BookListingId != null) query = query.Where(x => x.BookListingId == filter.BookListingId);
        if (filter.PromotionPlanId != null) query = query.Where(x => x.PromotionPlanId == filter.PromotionPlanId);
        if (filter.Status != null) query = query.Where(x => x.Status == filter.Status);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Promotion?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.Promotions.AsNoTracking().Where(x => admin || x.BookListing.UserId == me).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Promotion?> AddAsync(Promotion entity)
    {
        var me = user.Id;
        if (!user.IsAdmin) entity.Status = PromotionStatus.Cancelled;
        if (!user.IsAdmin && !(await db.BookListings.AnyAsync(l => l.Id == entity.BookListingId && l.UserId == me))) return null;
        db.Promotions.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Promotion entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.Promotions.Where(x => admin || false).AnyAsync(x => x.Id == entity.Id)) return false;
        db.Promotions.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.Promotions.Where(x => admin || x.BookListing.UserId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
