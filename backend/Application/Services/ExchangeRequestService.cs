using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class ExchangeRequestService(IExchangeRequestRepository repository) : IExchangeRequestService
{
    public async Task<ApiResponse<List<ExchangeNoticeDto>>> GetNoticesAsync()
        => ApiResponse<List<ExchangeNoticeDto>>.Ok(await repository.GetNoticesAsync());

    public async Task<ApiResponse<List<ExchangeRequestDto>>> GetAllAsync(ExchangeRequestFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<ExchangeRequestDto>>.Ok(data.Select(x => new ExchangeRequestDto { Id = x.Id, BookListingId = x.BookListingId, RequesterId = x.RequesterId, Comment = x.Comment, Status = x.Status, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<ExchangeRequestDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<ExchangeRequestDto>.NotFound()
            : ApiResponse<ExchangeRequestDto>.Ok(new ExchangeRequestDto { Id = x.Id, BookListingId = x.BookListingId, RequesterId = x.RequesterId, Comment = x.Comment, Status = x.Status, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateExchangeRequestDto dto)
    {
        var entity = await repository.AddAsync(new ExchangeRequest { BookListingId = dto.BookListingId, RequesterId = dto.RequesterId ?? "", Comment = dto.Comment, Status = dto.Status });
        return entity == null
            ? ApiResponse<int>.Fail(400, "Проверь предложение. Возможно, заявка уже отправлена или книга недоступна для обмена.")
            : ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateExchangeRequestDto dto)
    {
        var ok = await repository.UpdateAsync(new ExchangeRequest { Id = id, BookListingId = dto.BookListingId, RequesterId = dto.RequesterId ?? "", Comment = dto.Comment, Status = dto.Status });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.Fail(409, "Заявка уже обработана или недоступна.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
