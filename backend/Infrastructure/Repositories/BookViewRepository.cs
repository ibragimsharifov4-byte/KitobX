using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookViewRepository(KitobXDbContext db, CurrentUser user) : IBookViewRepository
{
    public Task<List<BookView>> GetAllAsync(BookViewFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.BookViews.AsNoTracking().Where(x => admin || x.UserId == me);
        if (filter.BookId != null) query = query.Where(x => x.BookId == filter.BookId);
        if (filter.UserId != null) query = query.Where(x => x.UserId == filter.UserId);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<BookView?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.BookViews.AsNoTracking().Where(x => admin || x.UserId == me).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<BookView> AddAsync(BookView entity)
    {
        if (!user.IsAdmin || entity.UserId == "") entity.UserId = user.Id;
        db.BookViews.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(BookView entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.BookViews.Where(x => admin || x.UserId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        db.BookViews.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.UserId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.BookViews.Where(x => admin || x.UserId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
