using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IReportService
{
    Task<ApiResponse<List<ReportDto>>> GetAllAsync(ReportFilter filter);
    Task<ApiResponse<ReportDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateReportDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateReportDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
