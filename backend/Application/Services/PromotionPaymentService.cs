using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class PromotionPaymentService(IPromotionPaymentRepository repository) : IPromotionPaymentService
{
    public async Task<ApiResponse<List<PromotionPaymentDto>>> GetAllAsync(PromotionPaymentFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<PromotionPaymentDto>>.Ok(data.Select(x => new PromotionPaymentDto { Id = x.Id, PromotionId = x.PromotionId, Amount = x.Amount, Method = x.Method, Status = x.Status, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<PromotionPaymentDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<PromotionPaymentDto>.NotFound()
            : ApiResponse<PromotionPaymentDto>.Ok(new PromotionPaymentDto { Id = x.Id, PromotionId = x.PromotionId, Amount = x.Amount, Method = x.Method, Status = x.Status, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreatePromotionPaymentDto dto)
    {
        var entity = await repository.AddAsync(new PromotionPayment { PromotionId = dto.PromotionId, Amount = dto.Amount, Method = dto.Method, Status = dto.Status });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreatePromotionPaymentDto dto)
    {
        var ok = await repository.UpdateAsync(new PromotionPayment { Id = id, PromotionId = dto.PromotionId, Amount = dto.Amount, Method = dto.Method, Status = dto.Status });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
