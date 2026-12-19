using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IExchangeOfferRepository
{
    Task<List<ExchangeOffer>> GetAllAsync(ExchangeOfferFilter filter);
    Task<ExchangeOffer?> GetByIdAsync(int id);
    Task<ExchangeOffer?> AddAsync(ExchangeOffer entity);
    Task<bool> UpdateAsync(ExchangeOffer entity);
    Task<bool> DeleteAsync(int id);
}
