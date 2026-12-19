using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IPromotionService
{
    Task<ApiResponse<List<PromotionDto>>> GetAllAsync(PromotionFilter filter);
    Task<ApiResponse<PromotionDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreatePromotionDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreatePromotionDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
