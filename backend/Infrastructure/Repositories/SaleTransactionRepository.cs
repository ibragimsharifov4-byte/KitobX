using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class SaleTransactionRepository(KitobXDbContext db) : ISaleTransactionRepository
{
    public Task<List<SaleTransaction>> GetAllAsync(SaleTransactionFilter filter)
    {
        var query = db.SaleTransactions.AsNoTracking();
        if (filter.PurchaseRequestId != null) query = query.Where(x => x.PurchaseRequestId == filter.PurchaseRequestId);
        if (filter.Status != null) query = query.Where(x => x.Status == filter.Status);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<SaleTransaction?> GetByIdAsync(int id) => db.SaleTransactions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<SaleTransaction> AddAsync(SaleTransaction entity)
    {
        db.SaleTransactions.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(SaleTransaction entity)
    {
        if (!await db.SaleTransactions.AnyAsync(x => x.Id == entity.Id)) return false;
        db.SaleTransactions.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id) => await db.SaleTransactions.Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
}
