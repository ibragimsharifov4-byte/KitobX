using Application.DTOs;
using Application.Interfaces.Services;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace WebApi.Controllers;

[ApiController]
[Asp.Versioning.ApiVersion("1.0")]
[Route("api/v1/[controller]")]
[Route("api/[controller]")]
[Authorize]
public class ReportsController(IReportService service) : ControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpGet("page")]
    public async Task<ApiResponse<PagedResponse<ReportDto>>> Page([FromQuery] ReportFilter filter, [FromQuery] PaginationFilter page, CancellationToken ct) =>
        ApiResponse<PagedResponse<ReportDto>>.Ok(await service.PageAsync(filter, page, ct));

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public Task<ApiResponse<List<ReportDto>>> GetAll([FromQuery] ReportFilter filter) => service.GetAllAsync(filter);

    [Authorize(Roles = "Admin")]
    [HttpGet("{id:int}")]
    public Task<ApiResponse<ReportDto>> GetById(int id) => service.GetByIdAsync(id);

    [HttpPost]
    public Task<ApiResponse<int>> Create(CreateReportDto dto) => service.CreateAsync(dto);

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public Task<ApiResponse<bool>> Update(int id, CreateReportDto dto) => service.UpdateAsync(id, dto);

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public Task<ApiResponse<bool>> Delete(int id) => service.DeleteAsync(id);
}
