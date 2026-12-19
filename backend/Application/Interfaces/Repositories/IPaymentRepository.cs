using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IPaymentRepository
{
    Task<List<Payment>> GetAllAsync(PaymentFilter filter);
    Task<Payment?> GetByIdAsync(int id);
    Task<Payment> AddAsync(Payment entity);
    Task<bool> UpdateAsync(Payment entity);
    Task<bool> DeleteAsync(int id);
}
