using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ModerationActionRepository(KitobXDbContext db, CurrentUser user) : IModerationActionRepository
{
    public Task<List<ModerationAction>> GetAllAsync(ModerationActionFilter filter)
    {
        var query = db.ModerationActions.AsNoTracking();
        if (filter.ReportId != null) query = query.Where(x => x.ReportId == filter.ReportId);
        if (filter.AdminId != null) query = query.Where(x => x.AdminId == filter.AdminId);
        if (!string.IsNullOrWhiteSpace(filter.Note)) query = query.Where(x => EF.Functions.ILike(x.Note, $"%{filter.Note}%"));
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<ModerationAction?> GetByIdAsync(int id) => db.ModerationActions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<ModerationAction> AddAsync(ModerationAction entity)
    {
        if (!user.IsAdmin || entity.AdminId == "") entity.AdminId = user.Id;
        db.ModerationActions.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(ModerationAction entity)
    {
        if (!await db.ModerationActions.AnyAsync(x => x.Id == entity.Id)) return false;
        db.ModerationActions.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.AdminId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id) => await db.ModerationActions.Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
}
