using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IUserRatingRepository
{
    Task<List<UserRating>> GetAllAsync(UserRatingFilter filter);
    Task<UserRating?> GetByIdAsync(int id);
    Task<UserRating?> AddAsync(UserRating entity);
    Task<bool> UpdateAsync(UserRating entity);
    Task<bool> DeleteAsync(int id);
}
