using Application.Responses;
using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IReportRepository
{
    Task<PagedResponse<ReportDto>> PageAsync(ReportFilter filter, PaginationFilter page, CancellationToken ct);
    Task<List<Report>> GetAllAsync(ReportFilter filter);
    Task<Report?> GetByIdAsync(int id);
    Task<Report> AddAsync(Report entity);
    Task<bool> UpdateAsync(Report entity);
    Task<bool> DeleteAsync(int id);
}
