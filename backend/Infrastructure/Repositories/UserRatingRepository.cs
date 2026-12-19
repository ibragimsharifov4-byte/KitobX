using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRatingRepository(KitobXDbContext db, CurrentUser user) : IUserRatingRepository
{
    public Task<List<UserRating>> GetAllAsync(UserRatingFilter filter)
    {
        var query = db.UserRatings.AsNoTracking();
        if (filter.UserId != null) query = query.Where(x => x.UserId == filter.UserId);
        if (filter.RaterId != null) query = query.Where(x => x.RaterId == filter.RaterId);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<UserRating?> GetByIdAsync(int id) => db.UserRatings.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<UserRating?> AddAsync(UserRating entity)
    {
        var me = user.Id;
        if (!user.IsAdmin || entity.RaterId == "") entity.RaterId = user.Id;
        if (!user.IsAdmin && !(entity.UserId != me)) return null;
        db.UserRatings.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(UserRating entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.UserRatings.Where(x => admin || x.RaterId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        db.UserRatings.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.RaterId).IsModified = false;
        db.Entry(entity).Property(x => x.UserId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.UserRatings.Where(x => admin || x.RaterId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
