using Application.Responses;
using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ReviewRepository(KitobXDbContext db, CurrentUser user) : IReviewRepository
{
    private IQueryable<Review> Query(ReviewFilter filter)
    {
        var query = db.Reviews.AsNoTracking();
        if (filter.BookId != null) query = query.Where(x => x.BookId == filter.BookId);
        if (filter.UserId != null) query = query.Where(x => x.UserId == filter.UserId);
        if (!string.IsNullOrWhiteSpace(filter.Text)) query = query.Where(x => EF.Functions.ILike(x.Text, $"%{filter.Text}%"));
        return query;
    }

    public Task<PagedResponse<ReviewDto>> PageAsync(ReviewFilter filter, PaginationFilter page, CancellationToken ct)
    {
        var query = Query(filter);
        return query.OrderByDescending(x => x.Id).Select(x => new ReviewDto { Id = x.Id,
            BookId = x.BookId,
            UserId = x.UserId,
            Text = x.Text,
            Rating = x.Rating,
            CreatedAt = x.CreatedAt }).PageAsync(page, ct);
    }

    public Task<List<Review>> GetAllAsync(ReviewFilter filter)
    {
        return Query(filter).OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Review?> GetByIdAsync(int id) => db.Reviews.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Review> AddAsync(Review entity)
    {
        if (!user.IsAdmin || entity.UserId == "") entity.UserId = user.Id;
        db.Reviews.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Review entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.Reviews.Where(x => admin || x.UserId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        db.Reviews.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.UserId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.Reviews.Where(x => admin || x.UserId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
