using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserAddressRepository(KitobXDbContext db, CurrentUser user) : IUserAddressRepository
{
    public Task<List<UserAddress>> GetAllAsync(UserAddressFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.UserAddresss.AsNoTracking().Where(x => admin || x.UserId == me);
        if (filter.UserId != null) query = query.Where(x => x.UserId == filter.UserId);
        if (!string.IsNullOrWhiteSpace(filter.City)) query = query.Where(x => EF.Functions.ILike(x.City, $"%{filter.City}%"));
        if (!string.IsNullOrWhiteSpace(filter.Street)) query = query.Where(x => EF.Functions.ILike(x.Street, $"%{filter.Street}%"));
        if (!string.IsNullOrWhiteSpace(filter.House)) query = query.Where(x => EF.Functions.ILike(x.House, $"%{filter.House}%"));
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<UserAddress?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.UserAddresss.AsNoTracking().Where(x => admin || x.UserId == me).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<UserAddress> AddAsync(UserAddress entity)
    {
        if (!user.IsAdmin || entity.UserId == "") entity.UserId = user.Id;
        db.UserAddresss.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(UserAddress entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.UserAddresss.Where(x => admin || x.UserId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        db.UserAddresss.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.UserId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.UserAddresss.Where(x => admin || x.UserId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
