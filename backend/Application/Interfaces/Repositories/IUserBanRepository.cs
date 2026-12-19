using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IUserBanRepository
{
    Task<List<UserBan>> GetAllAsync(UserBanFilter filter);
    Task<UserBan?> GetByIdAsync(int id);
    Task<UserBan> AddAsync(UserBan entity);
    Task<bool> UpdateAsync(UserBan entity);
    Task<bool> DeleteAsync(int id);
}
