using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IUserProfileRepository
{
    Task<List<UserProfile>> GetAllAsync(UserProfileFilter filter);
    Task<UserProfile?> GetByIdAsync(int id);
    Task<UserProfile> AddAsync(UserProfile entity);
    Task<bool> UpdateAsync(UserProfile entity);
    Task<bool> DeleteAsync(int id);
}
