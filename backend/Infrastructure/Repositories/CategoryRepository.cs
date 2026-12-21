using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CategoryRepository(KitobXDbContext db) : ICategoryRepository
{
    public Task<bool> NameExists(string name, int exceptId) =>
        db.Categories.AnyAsync(c => c.Id != exceptId && c.Name.Trim().ToLower() == name.ToLower());

    public Task<List<Category>> GetAllAsync(CategoryFilter filter)
    {
        var query = db.Categories.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Name)) query = query.Where(x => EF.Functions.ILike(x.Name, $"%{filter.Name}%"));
        if (!string.IsNullOrWhiteSpace(filter.Description)) query = query.Where(x => EF.Functions.ILike(x.Description, $"%{filter.Description}%"));
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Category?> GetByIdAsync(int id) => db.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Category> AddAsync(Category entity)
    {
        db.Categories.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Category entity)
    {
        if (!await db.Categories.AnyAsync(x => x.Id == entity.Id)) return false;
        db.Categories.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"""SELECT "Id" FROM "Categories" WHERE "Id" = {id} FOR UPDATE""");
        if (await db.Books.AnyAsync(x => x.CategoryId == id)) return false;
        var deleted = await db.Categories.Where(x => x.Id == id).ExecuteDeleteAsync();
        await tx.CommitAsync();
        return deleted > 0;
    }
}
