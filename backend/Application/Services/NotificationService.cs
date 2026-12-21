using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class NotificationService(INotificationRepository repository) : INotificationService
{
    public Task<PagedResponse<NotificationDto>> PageAsync(NotificationFilter filter, PaginationFilter page, CancellationToken ct) => repository.PageAsync(filter, page, ct);

    public async Task<ApiResponse<List<NotificationDto>>> GetAllAsync(NotificationFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<NotificationDto>>.Ok(data.Select(x => new NotificationDto { Id = x.Id, UserId = x.UserId, Text = x.Text, Type = x.Type, IsRead = x.IsRead, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<NotificationDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<NotificationDto>.NotFound()
            : ApiResponse<NotificationDto>.Ok(new NotificationDto { Id = x.Id, UserId = x.UserId, Text = x.Text, Type = x.Type, IsRead = x.IsRead, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateNotificationDto dto)
    {
        var entity = await repository.AddAsync(new Notification { UserId = dto.UserId ?? "", Text = dto.Text, Type = dto.Type, IsRead = dto.IsRead });
        return entity == null
            ? ApiResponse<int>.Fail(403, "Forbidden")
            : ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateNotificationDto dto)
    {
        var ok = await repository.UpdateAsync(new Notification { Id = id, UserId = dto.UserId ?? "", Text = dto.Text, Type = dto.Type, IsRead = dto.IsRead });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
