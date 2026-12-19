using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IPromotionPaymentRepository
{
    Task<List<PromotionPayment>> GetAllAsync(PromotionPaymentFilter filter);
    Task<PromotionPayment?> GetByIdAsync(int id);
    Task<PromotionPayment> AddAsync(PromotionPayment entity);
    Task<bool> UpdateAsync(PromotionPayment entity);
    Task<bool> DeleteAsync(int id);
}
