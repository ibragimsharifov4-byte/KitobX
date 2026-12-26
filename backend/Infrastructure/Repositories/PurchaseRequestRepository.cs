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
        entity.BuyerId = me;
        entity.Status = PurchaseStatus.Pending;
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(21, {entity.BookListingId})");
        if (!await db.BookListings.AnyAsync(l => l.Id == entity.BookListingId && l.UserId != me && l.Status == ListingStatus.Active)
            || await db.Reservations.AnyAsync(x => x.ListingId == entity.BookListingId && x.BuyerId != me && x.ClosedAt == null && x.ExpiresAt > DateTime.UtcNow)) return null;
        db.PurchaseRequests.Add(entity);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(PurchaseRequest entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (entity.Status is not (PurchaseStatus.Accepted or PurchaseStatus.Rejected or PurchaseStatus.Cancelled)) return false;
        var request = await db.PurchaseRequests.AsNoTracking().SingleOrDefaultAsync(x => x.Id == entity.Id);
        if (request == null) return false;
        var id = request.BookListingId;
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(21, {id})");
        var listing = await db.BookListings.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        if (listing == null || listing.Status != ListingStatus.Active) return false;
        if (!admin && (entity.Status == PurchaseStatus.Cancelled ? request.BuyerId != me : listing.UserId != me)) return false;
        if (entity.Status == PurchaseStatus.Accepted &&
            (await db.Reservations.AnyAsync(x => x.ListingId == id && x.BuyerId != request.BuyerId && x.ClosedAt == null && x.ExpiresAt > DateTime.UtcNow)
            || await db.PurchaseRequests.AnyAsync(x => x.BookListingId == id && x.Status == PurchaseStatus.Accepted))) return false;
        var changed = await db.PurchaseRequests.Where(x => x.Id == entity.Id && x.Status == PurchaseStatus.Pending)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, entity.Status));
        await tx.CommitAsync();
        return changed == 1;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.PurchaseRequests.Where(x => admin || x.BuyerId == me).Where(x => x.Id == id && x.Status == PurchaseStatus.Pending).ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, PurchaseStatus.Cancelled)) > 0;
    }
}
