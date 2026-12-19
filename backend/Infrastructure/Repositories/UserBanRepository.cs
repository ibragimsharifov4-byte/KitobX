using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserBanRepository(KitobXDbContext db) : IUserBanRepository
{
    public Task<List<UserBan>> GetAllAsync(UserBanFilter filter)
    {
        var query = db.UserBans.AsNoTracking();
        if (filter.UserId != null) query = query.Where(x => x.UserId == filter.UserId);
        if (!string.IsNullOrWhiteSpace(filter.Reason)) query = query.Where(x => EF.Functions.ILike(x.Reason, $"%{filter.Reason}%"));
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<UserBan?> GetByIdAsync(int id) => db.UserBans.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<UserBan> AddAsync(UserBan entity)
    {
        db.UserBans.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(UserBan entity)
    {
        if (!await db.UserBans.AnyAsync(x => x.Id == entity.Id)) return false;
        db.UserBans.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id) => await db.UserBans.Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
}
