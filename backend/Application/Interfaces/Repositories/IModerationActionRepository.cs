using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IModerationActionRepository
{
    Task<List<ModerationAction>> GetAllAsync(ModerationActionFilter filter);
    Task<ModerationAction?> GetByIdAsync(int id);
    Task<ModerationAction> AddAsync(ModerationAction entity);
    Task<bool> UpdateAsync(ModerationAction entity);
    Task<bool> DeleteAsync(int id);
}
