using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface INotificationPreferenceRepository
{
    Task<List<NotificationPreference>> GetAllAsync(NotificationPreferenceFilter filter);
    Task<NotificationPreference?> GetByIdAsync(int id);
    Task<NotificationPreference> AddAsync(NotificationPreference entity);
    Task<bool> UpdateAsync(NotificationPreference entity);
    Task<bool> DeleteAsync(int id);
}
