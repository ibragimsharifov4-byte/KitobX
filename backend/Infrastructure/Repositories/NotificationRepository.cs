using Application.Responses;
using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class NotificationRepository(KitobXDbContext db, CurrentUser user) : INotificationRepository
{
    private IQueryable<Notification> Query(NotificationFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.Notifications.AsNoTracking().Where(x => admin || x.UserId == me);
        if (filter.UserId != null) query = query.Where(x => x.UserId == filter.UserId);
        if (!string.IsNullOrWhiteSpace(filter.Text)) query = query.Where(x => EF.Functions.ILike(x.Text, $"%{filter.Text}%"));
        if (filter.Type != null) query = query.Where(x => x.Type == filter.Type);
        if (filter.IsRead != null) query = query.Where(x => x.IsRead == filter.IsRead);
        return query;
    }

    public Task<PagedResponse<NotificationDto>> PageAsync(NotificationFilter filter, PaginationFilter page, CancellationToken ct)
    {
        var query = Query(filter);
        return query.OrderByDescending(x => x.Id).Select(x => new NotificationDto { Id = x.Id,
            UserId = x.UserId,
            Text = x.Text,
            Type = x.Type,
            IsRead = x.IsRead,
            CreatedAt = x.CreatedAt }).PageAsync(page, ct);
    }

    public Task<List<Notification>> GetAllAsync(NotificationFilter filter)
    {
        return Query(filter).OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Notification?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.Notifications.AsNoTracking().Where(x => admin || x.UserId == me).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Notification?> AddAsync(Notification entity)
    {
        if (!user.IsAdmin || entity.UserId == "") entity.UserId = user.Id;
        if (!user.IsAdmin) return null;
        db.Notifications.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Notification entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.Notifications.Where(x => admin || x.UserId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        db.Notifications.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.UserId).IsModified = false;
        db.Entry(entity).Property(x => x.Text).IsModified = false;
        db.Entry(entity).Property(x => x.Type).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.Notifications.Where(x => admin || x.UserId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
