using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class NotificationPreferenceService(INotificationPreferenceRepository repository) : INotificationPreferenceService
{
    public async Task<ApiResponse<List<NotificationPreferenceDto>>> GetAllAsync(NotificationPreferenceFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<NotificationPreferenceDto>>.Ok(data.Select(x => new NotificationPreferenceDto { Id = x.Id, UserId = x.UserId, EmailEnabled = x.EmailEnabled, PushEnabled = x.PushEnabled, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<NotificationPreferenceDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<NotificationPreferenceDto>.NotFound()
            : ApiResponse<NotificationPreferenceDto>.Ok(new NotificationPreferenceDto { Id = x.Id, UserId = x.UserId, EmailEnabled = x.EmailEnabled, PushEnabled = x.PushEnabled, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateNotificationPreferenceDto dto)
    {
        var entity = await repository.AddAsync(new NotificationPreference { UserId = dto.UserId ?? "", EmailEnabled = dto.EmailEnabled, PushEnabled = dto.PushEnabled });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateNotificationPreferenceDto dto)
    {
        var ok = await repository.UpdateAsync(new NotificationPreference { Id = id, UserId = dto.UserId ?? "", EmailEnabled = dto.EmailEnabled, PushEnabled = dto.PushEnabled });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
