using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ReportRepository(KitobXDbContext db, CurrentUser user) : IReportRepository
{
    public Task<List<Report>> GetAllAsync(ReportFilter filter)
    {
        var query = db.Reports.AsNoTracking();
        if (filter.ReporterId != null) query = query.Where(x => x.ReporterId == filter.ReporterId);
        if (filter.BookListingId != null) query = query.Where(x => x.BookListingId == filter.BookListingId);
        if (filter.Reason != null) query = query.Where(x => x.Reason == filter.Reason);
        if (!string.IsNullOrWhiteSpace(filter.Comment)) query = query.Where(x => EF.Functions.ILike(x.Comment, $"%{filter.Comment}%"));
        if (filter.Status != null) query = query.Where(x => x.Status == filter.Status);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Report?> GetByIdAsync(int id) => db.Reports.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Report> AddAsync(Report entity)
    {
        if (!user.IsAdmin || entity.ReporterId == "") entity.ReporterId = user.Id;
        if (!user.IsAdmin) entity.Status = ModerationStatus.Pending;
        db.Reports.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Report entity)
    {
        if (!await db.Reports.AnyAsync(x => x.Id == entity.Id)) return false;
        db.Reports.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.ReporterId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id) => await db.Reports.Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
}
