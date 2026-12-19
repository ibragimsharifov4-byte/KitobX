using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class ExchangeHistoryService(IExchangeHistoryRepository repository) : IExchangeHistoryService
{
    public async Task<ApiResponse<List<ExchangeHistoryDto>>> GetAllAsync(ExchangeHistoryFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<ExchangeHistoryDto>>.Ok(data.Select(x => new ExchangeHistoryDto { Id = x.Id, ExchangeRequestId = x.ExchangeRequestId, Status = x.Status, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<ExchangeHistoryDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<ExchangeHistoryDto>.NotFound()
            : ApiResponse<ExchangeHistoryDto>.Ok(new ExchangeHistoryDto { Id = x.Id, ExchangeRequestId = x.ExchangeRequestId, Status = x.Status, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateExchangeHistoryDto dto)
    {
        var entity = await repository.AddAsync(new ExchangeHistory { ExchangeRequestId = dto.ExchangeRequestId, Status = dto.Status });
        return entity == null
            ? ApiResponse<int>.Fail(403, "Forbidden")
            : ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateExchangeHistoryDto dto)
    {
        var ok = await repository.UpdateAsync(new ExchangeHistory { Id = id, ExchangeRequestId = dto.ExchangeRequestId, Status = dto.Status });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
