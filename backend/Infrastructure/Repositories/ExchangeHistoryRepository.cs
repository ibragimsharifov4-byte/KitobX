using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ExchangeHistoryRepository(KitobXDbContext db, CurrentUser user) : IExchangeHistoryRepository
{
    public Task<List<ExchangeHistory>> GetAllAsync(ExchangeHistoryFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.ExchangeHistories.AsNoTracking().Where(x => admin || x.ExchangeRequest.RequesterId == me || x.ExchangeRequest.BookListing.UserId == me);
        if (filter.ExchangeRequestId != null) query = query.Where(x => x.ExchangeRequestId == filter.ExchangeRequestId);
        if (filter.Status != null) query = query.Where(x => x.Status == filter.Status);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<ExchangeHistory?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.ExchangeHistories.AsNoTracking().Where(x => admin || x.ExchangeRequest.RequesterId == me || x.ExchangeRequest.BookListing.UserId == me).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<ExchangeHistory?> AddAsync(ExchangeHistory entity)
    {
        if (!user.IsAdmin) return null;
        db.ExchangeHistories.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(ExchangeHistory entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.ExchangeHistories.Where(x => admin || false).AnyAsync(x => x.Id == entity.Id)) return false;
        db.ExchangeHistories.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.ExchangeHistories.Where(x => admin || false).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
