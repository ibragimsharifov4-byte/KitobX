using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IPaymentService
{
    Task<ApiResponse<List<PaymentDto>>> GetAllAsync(PaymentFilter filter);
    Task<ApiResponse<PaymentDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreatePaymentDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreatePaymentDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
