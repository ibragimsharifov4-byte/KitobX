using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface INotificationPreferenceService
{
    Task<ApiResponse<List<NotificationPreferenceDto>>> GetAllAsync(NotificationPreferenceFilter filter);
    Task<ApiResponse<NotificationPreferenceDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateNotificationPreferenceDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateNotificationPreferenceDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
