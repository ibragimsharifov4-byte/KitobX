using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IPromotionRepository
{
    Task<List<Promotion>> GetAllAsync(PromotionFilter filter);
    Task<Promotion?> GetByIdAsync(int id);
    Task<Promotion?> AddAsync(Promotion entity);
    Task<bool> UpdateAsync(Promotion entity);
    Task<bool> DeleteAsync(int id);
}
