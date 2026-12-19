using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface ISaleTransactionRepository
{
    Task<List<SaleTransaction>> GetAllAsync(SaleTransactionFilter filter);
    Task<SaleTransaction?> GetByIdAsync(int id);
    Task<SaleTransaction> AddAsync(SaleTransaction entity);
    Task<bool> UpdateAsync(SaleTransaction entity);
    Task<bool> DeleteAsync(int id);
}
