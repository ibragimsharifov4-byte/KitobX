using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class ExchangeOfferService(IExchangeOfferRepository repository) : IExchangeOfferService
{
    public async Task<ApiResponse<List<ExchangeOfferDto>>> GetAllAsync(ExchangeOfferFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<ExchangeOfferDto>>.Ok(data.Select(x => new ExchangeOfferDto { Id = x.Id, ExchangeRequestId = x.ExchangeRequestId, BookListingId = x.BookListingId, Comment = x.Comment, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<ExchangeOfferDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<ExchangeOfferDto>.NotFound()
            : ApiResponse<ExchangeOfferDto>.Ok(new ExchangeOfferDto { Id = x.Id, ExchangeRequestId = x.ExchangeRequestId, BookListingId = x.BookListingId, Comment = x.Comment, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateExchangeOfferDto dto)
    {
        var entity = await repository.AddAsync(new ExchangeOffer { ExchangeRequestId = dto.ExchangeRequestId, BookListingId = dto.BookListingId, Comment = dto.Comment });
        return entity == null
            ? ApiResponse<int>.Fail(403, "Forbidden")
            : ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateExchangeOfferDto dto)
    {
        var ok = await repository.UpdateAsync(new ExchangeOffer { Id = id, ExchangeRequestId = dto.ExchangeRequestId, BookListingId = dto.BookListingId, Comment = dto.Comment });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
