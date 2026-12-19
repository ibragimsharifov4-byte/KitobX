using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class PurchaseRequestService(IPurchaseRequestRepository repository) : IPurchaseRequestService
{
    public async Task<ApiResponse<List<PurchaseRequestDto>>> GetAllAsync(PurchaseRequestFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<PurchaseRequestDto>>.Ok(data.Select(x => new PurchaseRequestDto { Id = x.Id, BookListingId = x.BookListingId, BuyerId = x.BuyerId, Comment = x.Comment, Status = x.Status, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<PurchaseRequestDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<PurchaseRequestDto>.NotFound()
            : ApiResponse<PurchaseRequestDto>.Ok(new PurchaseRequestDto { Id = x.Id, BookListingId = x.BookListingId, BuyerId = x.BuyerId, Comment = x.Comment, Status = x.Status, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreatePurchaseRequestDto dto)
    {
        var entity = await repository.AddAsync(new PurchaseRequest { BookListingId = dto.BookListingId, BuyerId = dto.BuyerId ?? "", Comment = dto.Comment, Status = dto.Status });
        return entity == null
            ? ApiResponse<int>.Fail(403, "Forbidden")
            : ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreatePurchaseRequestDto dto)
    {
        var ok = await repository.UpdateAsync(new PurchaseRequest { Id = id, BookListingId = dto.BookListingId, BuyerId = dto.BuyerId ?? "", Comment = dto.Comment, Status = dto.Status });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
