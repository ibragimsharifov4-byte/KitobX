using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IExchangeOfferService
{
    Task<ApiResponse<List<ExchangeOfferDto>>> GetAllAsync(ExchangeOfferFilter filter);
    Task<ApiResponse<ExchangeOfferDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateExchangeOfferDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateExchangeOfferDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
