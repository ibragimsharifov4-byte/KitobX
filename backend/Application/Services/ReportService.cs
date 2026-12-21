using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class ReportService(IReportRepository repository) : IReportService
{
    public Task<PagedResponse<ReportDto>> PageAsync(ReportFilter filter, PaginationFilter page, CancellationToken ct) => repository.PageAsync(filter, page, ct);

    public async Task<ApiResponse<List<ReportDto>>> GetAllAsync(ReportFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<ReportDto>>.Ok(data.Select(x => new ReportDto { Id = x.Id, ReporterId = x.ReporterId, BookListingId = x.BookListingId, Reason = x.Reason, Comment = x.Comment, Status = x.Status, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<ReportDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<ReportDto>.NotFound()
            : ApiResponse<ReportDto>.Ok(new ReportDto { Id = x.Id, ReporterId = x.ReporterId, BookListingId = x.BookListingId, Reason = x.Reason, Comment = x.Comment, Status = x.Status, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateReportDto dto)
    {
        var entity = await repository.AddAsync(new Report { ReporterId = dto.ReporterId ?? "", BookListingId = dto.BookListingId, Reason = dto.Reason, Comment = dto.Comment, Status = dto.Status });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateReportDto dto)
    {
        var ok = await repository.UpdateAsync(new Report { Id = id, ReporterId = dto.ReporterId ?? "", BookListingId = dto.BookListingId, Reason = dto.Reason, Comment = dto.Comment, Status = dto.Status });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
