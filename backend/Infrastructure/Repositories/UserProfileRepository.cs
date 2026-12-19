using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserProfileRepository(KitobXDbContext db, CurrentUser user) : IUserProfileRepository
{
    public Task<List<UserProfile>> GetAllAsync(UserProfileFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.UserProfiles.AsNoTracking().Where(x => admin || x.UserId == me);
        if (filter.UserId != null) query = query.Where(x => x.UserId == filter.UserId);
        if (!string.IsNullOrWhiteSpace(filter.Bio)) query = query.Where(x => EF.Functions.ILike(x.Bio, $"%{filter.Bio}%"));
        if (!string.IsNullOrWhiteSpace(filter.City)) query = query.Where(x => EF.Functions.ILike(x.City, $"%{filter.City}%"));
        if (!string.IsNullOrWhiteSpace(filter.AvatarUrl)) query = query.Where(x => EF.Functions.ILike(x.AvatarUrl, $"%{filter.AvatarUrl}%"));
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<UserProfile?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.UserProfiles.AsNoTracking().Where(x => admin || x.UserId == me).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<UserProfile> AddAsync(UserProfile entity)
    {
        if (!user.IsAdmin || entity.UserId == "") entity.UserId = user.Id;
        db.UserProfiles.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(UserProfile entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.UserProfiles.Where(x => admin || x.UserId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        db.UserProfiles.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.UserId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.UserProfiles.Where(x => admin || x.UserId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
