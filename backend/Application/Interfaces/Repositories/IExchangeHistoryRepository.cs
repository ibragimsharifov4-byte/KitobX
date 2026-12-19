using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IExchangeHistoryRepository
{
    Task<List<ExchangeHistory>> GetAllAsync(ExchangeHistoryFilter filter);
    Task<ExchangeHistory?> GetByIdAsync(int id);
    Task<ExchangeHistory?> AddAsync(ExchangeHistory entity);
    Task<bool> UpdateAsync(ExchangeHistory entity);
    Task<bool> DeleteAsync(int id);
}
