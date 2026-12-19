using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ExchangeOfferRepository(KitobXDbContext db, CurrentUser user) : IExchangeOfferRepository
{
    public Task<List<ExchangeOffer>> GetAllAsync(ExchangeOfferFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.ExchangeOffers.AsNoTracking().Where(x => admin || x.ExchangeRequest.RequesterId == me || x.ExchangeRequest.BookListing.UserId == me);
        if (filter.ExchangeRequestId != null) query = query.Where(x => x.ExchangeRequestId == filter.ExchangeRequestId);
        if (filter.BookListingId != null) query = query.Where(x => x.BookListingId == filter.BookListingId);
        if (!string.IsNullOrWhiteSpace(filter.Comment)) query = query.Where(x => EF.Functions.ILike(x.Comment, $"%{filter.Comment}%"));
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<ExchangeOffer?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.ExchangeOffers.AsNoTracking().Where(x => admin || x.ExchangeRequest.RequesterId == me || x.ExchangeRequest.BookListing.UserId == me).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<ExchangeOffer?> AddAsync(ExchangeOffer entity)
    {
        var me = user.Id;
        if (!user.IsAdmin && !(await db.ExchangeRequests.AnyAsync(r => r.Id == entity.ExchangeRequestId && r.RequesterId == me)
            && await db.BookListings.AnyAsync(l => l.Id == entity.BookListingId && l.UserId == me))) return null;
        db.ExchangeOffers.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(ExchangeOffer entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.ExchangeOffers.Where(x => admin || x.ExchangeRequest.RequesterId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        db.ExchangeOffers.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.ExchangeRequestId).IsModified = false;
        db.Entry(entity).Property(x => x.BookListingId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.ExchangeOffers.Where(x => admin || x.ExchangeRequest.RequesterId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
