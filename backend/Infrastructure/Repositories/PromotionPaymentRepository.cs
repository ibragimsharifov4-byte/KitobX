using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PromotionPaymentRepository(KitobXDbContext db) : IPromotionPaymentRepository
{
    public Task<List<PromotionPayment>> GetAllAsync(PromotionPaymentFilter filter)
    {
        var query = db.PromotionPayments.AsNoTracking();
        if (filter.PromotionId != null) query = query.Where(x => x.PromotionId == filter.PromotionId);
        if (filter.Method != null) query = query.Where(x => x.Method == filter.Method);
        if (filter.Status != null) query = query.Where(x => x.Status == filter.Status);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<PromotionPayment?> GetByIdAsync(int id) => db.PromotionPayments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PromotionPayment> AddAsync(PromotionPayment entity)
    {
        db.PromotionPayments.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(PromotionPayment entity)
    {
        if (!await db.PromotionPayments.AnyAsync(x => x.Id == entity.Id)) return false;
        db.PromotionPayments.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id) => await db.PromotionPayments.Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
}
