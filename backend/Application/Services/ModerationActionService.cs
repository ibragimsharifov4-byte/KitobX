using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class ModerationActionService(IModerationActionRepository repository) : IModerationActionService
{
    public async Task<ApiResponse<List<ModerationActionDto>>> GetAllAsync(ModerationActionFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<ModerationActionDto>>.Ok(data.Select(x => new ModerationActionDto { Id = x.Id, ReportId = x.ReportId, AdminId = x.AdminId, Note = x.Note, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<ModerationActionDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<ModerationActionDto>.NotFound()
            : ApiResponse<ModerationActionDto>.Ok(new ModerationActionDto { Id = x.Id, ReportId = x.ReportId, AdminId = x.AdminId, Note = x.Note, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateModerationActionDto dto)
    {
        var entity = await repository.AddAsync(new ModerationAction { ReportId = dto.ReportId, AdminId = dto.AdminId ?? "", Note = dto.Note });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateModerationActionDto dto)
    {
        var ok = await repository.UpdateAsync(new ModerationAction { Id = id, ReportId = dto.ReportId, AdminId = dto.AdminId ?? "", Note = dto.Note });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
