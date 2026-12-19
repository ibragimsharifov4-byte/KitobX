using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PromotionPlanRepository(KitobXDbContext db) : IPromotionPlanRepository
{
    public Task<List<PromotionPlan>> GetAllAsync(PromotionPlanFilter filter)
    {
        var query = db.PromotionPlans.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Name)) query = query.Where(x => EF.Functions.ILike(x.Name, $"%{filter.Name}%"));
        if (filter.MinPrice != null) query = query.Where(x => x.Price >= filter.MinPrice);
        if (filter.MaxPrice != null) query = query.Where(x => x.Price <= filter.MaxPrice);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<PromotionPlan?> GetByIdAsync(int id) => db.PromotionPlans.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PromotionPlan> AddAsync(PromotionPlan entity)
    {
        db.PromotionPlans.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(PromotionPlan entity)
    {
        if (!await db.PromotionPlans.AnyAsync(x => x.Id == entity.Id)) return false;
        db.PromotionPlans.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id) => await db.PromotionPlans.Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
}
