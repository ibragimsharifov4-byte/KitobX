using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IExchangeHistoryService
{
    Task<ApiResponse<List<ExchangeHistoryDto>>> GetAllAsync(ExchangeHistoryFilter filter);
    Task<ApiResponse<ExchangeHistoryDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateExchangeHistoryDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateExchangeHistoryDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
