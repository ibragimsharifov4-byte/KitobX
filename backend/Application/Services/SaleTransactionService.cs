using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class SaleTransactionService(ISaleTransactionRepository repository) : ISaleTransactionService
{
    public async Task<ApiResponse<List<SaleTransactionDto>>> GetAllAsync(SaleTransactionFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<SaleTransactionDto>>.Ok(data.Select(x => new SaleTransactionDto { Id = x.Id, PurchaseRequestId = x.PurchaseRequestId, Amount = x.Amount, Status = x.Status, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<SaleTransactionDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<SaleTransactionDto>.NotFound()
            : ApiResponse<SaleTransactionDto>.Ok(new SaleTransactionDto { Id = x.Id, PurchaseRequestId = x.PurchaseRequestId, Amount = x.Amount, Status = x.Status, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateSaleTransactionDto dto)
    {
        var entity = await repository.AddAsync(new SaleTransaction { PurchaseRequestId = dto.PurchaseRequestId, Amount = dto.Amount, Status = dto.Status });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateSaleTransactionDto dto)
    {
        var ok = await repository.UpdateAsync(new SaleTransaction { Id = id, PurchaseRequestId = dto.PurchaseRequestId, Amount = dto.Amount, Status = dto.Status });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
