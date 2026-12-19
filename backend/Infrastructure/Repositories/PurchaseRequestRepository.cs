using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PurchaseRequestRepository(KitobXDbContext db, CurrentUser user) : IPurchaseRequestRepository
{
    public Task<List<PurchaseRequest>> GetAllAsync(PurchaseRequestFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.PurchaseRequests.AsNoTracking().Where(x => admin || x.BuyerId == me || x.BookListing.UserId == me);
        if (filter.BookListingId != null) query = query.Where(x => x.BookListingId == filter.BookListingId);
        if (filter.BuyerId != null) query = query.Where(x => x.BuyerId == filter.BuyerId);
        if (!string.IsNullOrWhiteSpace(filter.Comment)) query = query.Where(x => EF.Functions.ILike(x.Comment, $"%{filter.Comment}%"));
        if (filter.Status != null) query = query.Where(x => x.Status == filter.Status);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<PurchaseRequest?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.PurchaseRequests.AsNoTracking().Where(x => admin || x.BuyerId == me || x.BookListing.UserId == me).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<PurchaseRequest?> AddAsync(PurchaseRequest entity)
    {
        var me = user.Id;
        if (!user.IsAdmin || entity.BuyerId == "") entity.BuyerId = user.Id;
        if (!user.IsAdmin) entity.Status = PurchaseStatus.Pending;
        if (!user.IsAdmin && !(await db.BookListings.AnyAsync(l => l.Id == entity.BookListingId && l.UserId != me))) return null;
        db.PurchaseRequests.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(PurchaseRequest entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.PurchaseRequests.Where(x => admin || x.BookListing.UserId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        db.PurchaseRequests.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.BuyerId).IsModified = false;
        db.Entry(entity).Property(x => x.BookListingId).IsModified = false;
        db.Entry(entity).Property(x => x.Comment).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.PurchaseRequests.Where(x => admin || x.BuyerId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
