using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IPurchaseRequestRepository
{
    Task<List<PurchaseRequest>> GetAllAsync(PurchaseRequestFilter filter);
    Task<PurchaseRequest?> GetByIdAsync(int id);
    Task<PurchaseRequest?> AddAsync(PurchaseRequest entity);
    Task<bool> UpdateAsync(PurchaseRequest entity);
    Task<bool> DeleteAsync(int id);
}
