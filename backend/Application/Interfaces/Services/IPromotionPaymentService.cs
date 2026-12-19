using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IPromotionPaymentService
{
    Task<ApiResponse<List<PromotionPaymentDto>>> GetAllAsync(PromotionPaymentFilter filter);
    Task<ApiResponse<PromotionPaymentDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreatePromotionPaymentDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreatePromotionPaymentDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
