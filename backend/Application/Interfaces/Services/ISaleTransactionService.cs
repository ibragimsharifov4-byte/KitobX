using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface ISaleTransactionService
{
    Task<ApiResponse<List<SaleTransactionDto>>> GetAllAsync(SaleTransactionFilter filter);
    Task<ApiResponse<SaleTransactionDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateSaleTransactionDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateSaleTransactionDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
