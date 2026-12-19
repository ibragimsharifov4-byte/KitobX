using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class PromotionService(IPromotionRepository repository) : IPromotionService
{
    public async Task<ApiResponse<List<PromotionDto>>> GetAllAsync(PromotionFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<PromotionDto>>.Ok(data.Select(x => new PromotionDto { Id = x.Id, BookListingId = x.BookListingId, PromotionPlanId = x.PromotionPlanId, Status = x.Status, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<PromotionDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<PromotionDto>.NotFound()
            : ApiResponse<PromotionDto>.Ok(new PromotionDto { Id = x.Id, BookListingId = x.BookListingId, PromotionPlanId = x.PromotionPlanId, Status = x.Status, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreatePromotionDto dto)
    {
        var entity = await repository.AddAsync(new Promotion { BookListingId = dto.BookListingId, PromotionPlanId = dto.PromotionPlanId, Status = dto.Status });
        return entity == null
            ? ApiResponse<int>.Fail(403, "Forbidden")
            : ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreatePromotionDto dto)
    {
        var ok = await repository.UpdateAsync(new Promotion { Id = id, BookListingId = dto.BookListingId, PromotionPlanId = dto.PromotionPlanId, Status = dto.Status });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
