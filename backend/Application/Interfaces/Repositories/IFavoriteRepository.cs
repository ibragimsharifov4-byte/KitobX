using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IFavoriteRepository
{
    Task<List<Favorite>> GetAllAsync(FavoriteFilter filter);
    Task<Favorite?> GetByIdAsync(int id);
    Task<Favorite> AddAsync(Favorite entity);
    Task<bool> UpdateAsync(Favorite entity);
    Task<bool> DeleteAsync(int id);
}
