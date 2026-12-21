using Application.Responses;
using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface INotificationRepository
{
    Task<PagedResponse<NotificationDto>> PageAsync(NotificationFilter filter, PaginationFilter page, CancellationToken ct);
    Task<List<Notification>> GetAllAsync(NotificationFilter filter);
    Task<Notification?> GetByIdAsync(int id);
    Task<Notification?> AddAsync(Notification entity);
    Task<bool> UpdateAsync(Notification entity);
    Task<bool> DeleteAsync(int id);
}
