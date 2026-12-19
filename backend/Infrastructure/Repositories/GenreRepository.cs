using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class GenreRepository(KitobXDbContext db) : IGenreRepository
{
    public Task<List<Genre>> GetAllAsync(GenreFilter filter)
    {
        var query = db.Genres.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Name)) query = query.Where(x => EF.Functions.ILike(x.Name, $"%{filter.Name}%"));
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Genre?> GetByIdAsync(int id) => db.Genres.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Genre> AddAsync(Genre entity)
    {
        db.Genres.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Genre entity)
    {
        if (!await db.Genres.AnyAsync(x => x.Id == entity.Id)) return false;
        db.Genres.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id) => await db.Genres.Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
}
