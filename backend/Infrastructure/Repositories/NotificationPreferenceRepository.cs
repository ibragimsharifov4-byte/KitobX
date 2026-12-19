using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class NotificationPreferenceRepository(KitobXDbContext db, CurrentUser user) : INotificationPreferenceRepository
{
    public Task<List<NotificationPreference>> GetAllAsync(NotificationPreferenceFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.NotificationPreferences.AsNoTracking().Where(x => admin || x.UserId == me);
        if (filter.UserId != null) query = query.Where(x => x.UserId == filter.UserId);
        if (filter.EmailEnabled != null) query = query.Where(x => x.EmailEnabled == filter.EmailEnabled);
        if (filter.PushEnabled != null) query = query.Where(x => x.PushEnabled == filter.PushEnabled);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<NotificationPreference?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.NotificationPreferences.AsNoTracking().Where(x => admin || x.UserId == me).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<NotificationPreference> AddAsync(NotificationPreference entity)
    {
        if (!user.IsAdmin || entity.UserId == "") entity.UserId = user.Id;
        db.NotificationPreferences.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(NotificationPreference entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.NotificationPreferences.Where(x => admin || x.UserId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        db.NotificationPreferences.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.UserId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.NotificationPreferences.Where(x => admin || x.UserId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
