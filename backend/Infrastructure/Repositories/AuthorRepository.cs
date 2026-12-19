using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AuthorRepository(KitobXDbContext db) : IAuthorRepository
{
    public Task<List<Author>> GetAllAsync(AuthorFilter filter)
    {
        var query = db.Authors.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.FullName)) query = query.Where(x => EF.Functions.ILike(x.FullName, $"%{filter.FullName}%"));
        if (!string.IsNullOrWhiteSpace(filter.Biography)) query = query.Where(x => EF.Functions.ILike(x.Biography, $"%{filter.Biography}%"));
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Author?> GetByIdAsync(int id) => db.Authors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Author> AddAsync(Author entity)
    {
        db.Authors.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Author entity)
    {
        if (!await db.Authors.AnyAsync(x => x.Id == entity.Id)) return false;
        db.Authors.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id) => await db.Authors.Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
}
