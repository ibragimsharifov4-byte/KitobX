using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IPromotionPlanRepository
{
    Task<List<PromotionPlan>> GetAllAsync(PromotionPlanFilter filter);
    Task<PromotionPlan?> GetByIdAsync(int id);
    Task<PromotionPlan> AddAsync(PromotionPlan entity);
    Task<bool> UpdateAsync(PromotionPlan entity);
    Task<bool> DeleteAsync(int id);
}
