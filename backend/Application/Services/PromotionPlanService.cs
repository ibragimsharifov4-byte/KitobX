using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class PromotionPlanService(IPromotionPlanRepository repository) : IPromotionPlanService
{
    public async Task<ApiResponse<List<PromotionPlanDto>>> GetAllAsync(PromotionPlanFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<PromotionPlanDto>>.Ok(data.Select(x => new PromotionPlanDto { Id = x.Id, Name = x.Name, Price = x.Price, DurationDays = x.DurationDays, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<PromotionPlanDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<PromotionPlanDto>.NotFound()
            : ApiResponse<PromotionPlanDto>.Ok(new PromotionPlanDto { Id = x.Id, Name = x.Name, Price = x.Price, DurationDays = x.DurationDays, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreatePromotionPlanDto dto)
    {
        var entity = await repository.AddAsync(new PromotionPlan { Name = dto.Name, Price = dto.Price, DurationDays = dto.DurationDays });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreatePromotionPlanDto dto)
    {
        var ok = await repository.UpdateAsync(new PromotionPlan { Id = id, Name = dto.Name, Price = dto.Price, DurationDays = dto.DurationDays });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
