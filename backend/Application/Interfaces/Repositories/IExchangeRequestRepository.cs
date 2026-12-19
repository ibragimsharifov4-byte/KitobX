using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IExchangeRequestRepository
{
    Task<List<ExchangeNoticeDto>> GetNoticesAsync();
    Task<List<ExchangeRequest>> GetAllAsync(ExchangeRequestFilter filter);
    Task<ExchangeRequest?> GetByIdAsync(int id);
    Task<ExchangeRequest?> AddAsync(ExchangeRequest entity);
    Task<bool> UpdateAsync(ExchangeRequest entity);
    Task<bool> DeleteAsync(int id);
}
