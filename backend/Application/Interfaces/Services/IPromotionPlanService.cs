using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IPromotionPlanService
{
    Task<ApiResponse<List<PromotionPlanDto>>> GetAllAsync(PromotionPlanFilter filter);
    Task<ApiResponse<PromotionPlanDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreatePromotionPlanDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreatePromotionPlanDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
