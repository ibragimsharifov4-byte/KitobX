using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface INotificationService
{
    Task<PagedResponse<NotificationDto>> PageAsync(NotificationFilter filter, PaginationFilter page, CancellationToken ct);
    Task<ApiResponse<List<NotificationDto>>> GetAllAsync(NotificationFilter filter);
    Task<ApiResponse<NotificationDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateNotificationDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateNotificationDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
