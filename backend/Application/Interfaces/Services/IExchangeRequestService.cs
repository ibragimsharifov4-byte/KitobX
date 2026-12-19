using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IExchangeRequestService
{
    Task<ApiResponse<List<ExchangeNoticeDto>>> GetNoticesAsync();
    Task<ApiResponse<List<ExchangeRequestDto>>> GetAllAsync(ExchangeRequestFilter filter);
    Task<ApiResponse<ExchangeRequestDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateExchangeRequestDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateExchangeRequestDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
