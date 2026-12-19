using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PaymentRepository(KitobXDbContext db) : IPaymentRepository
{
    public Task<List<Payment>> GetAllAsync(PaymentFilter filter)
    {
        var query = db.Payments.AsNoTracking();
        if (filter.SaleTransactionId != null) query = query.Where(x => x.SaleTransactionId == filter.SaleTransactionId);
        if (filter.Method != null) query = query.Where(x => x.Method == filter.Method);
        if (filter.Status != null) query = query.Where(x => x.Status == filter.Status);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Payment?> GetByIdAsync(int id) => db.Payments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Payment> AddAsync(Payment entity)
    {
        db.Payments.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Payment entity)
    {
        if (!await db.Payments.AnyAsync(x => x.Id == entity.Id)) return false;
        db.Payments.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id) => await db.Payments.Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
}
