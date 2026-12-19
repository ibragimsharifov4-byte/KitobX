using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class PaymentService(IPaymentRepository repository) : IPaymentService
{
    public async Task<ApiResponse<List<PaymentDto>>> GetAllAsync(PaymentFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<PaymentDto>>.Ok(data.Select(x => new PaymentDto { Id = x.Id, SaleTransactionId = x.SaleTransactionId, Amount = x.Amount, Method = x.Method, Status = x.Status, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<PaymentDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<PaymentDto>.NotFound()
            : ApiResponse<PaymentDto>.Ok(new PaymentDto { Id = x.Id, SaleTransactionId = x.SaleTransactionId, Amount = x.Amount, Method = x.Method, Status = x.Status, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreatePaymentDto dto)
    {
        var entity = await repository.AddAsync(new Payment { SaleTransactionId = dto.SaleTransactionId, Amount = dto.Amount, Method = dto.Method, Status = dto.Status });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreatePaymentDto dto)
    {
        var ok = await repository.UpdateAsync(new Payment { Id = id, SaleTransactionId = dto.SaleTransactionId, Amount = dto.Amount, Method = dto.Method, Status = dto.Status });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
