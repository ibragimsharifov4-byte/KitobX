using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IPurchaseRequestService
{
    Task<ApiResponse<List<PurchaseRequestDto>>> GetAllAsync(PurchaseRequestFilter filter);
    Task<ApiResponse<PurchaseRequestDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreatePurchaseRequestDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreatePurchaseRequestDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
