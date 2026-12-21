using Application.DTOs;
using Application.Interfaces.Services;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace WebApi.Controllers;

[ApiController]
[Asp.Versioning.ApiVersion("1.0")]
[Route("api/v1/[controller]")]
[Route("api/[controller]")]
[Authorize]
public class ReviewsController(IReviewService service, IOutputCacheStore cache) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("page")]
    public async Task<ApiResponse<PagedResponse<ReviewDto>>> Page([FromQuery] ReviewFilter filter, [FromQuery] PaginationFilter page, CancellationToken ct) =>
        ApiResponse<PagedResponse<ReviewDto>>.Ok(await service.PageAsync(filter, page, ct));

    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "Review" })]
    [HttpGet]
    public Task<ApiResponse<List<ReviewDto>>> GetAll([FromQuery] ReviewFilter filter) => service.GetAllAsync(filter);

    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "Review" })]
    [HttpGet("{id:int}")]
    public Task<ApiResponse<ReviewDto>> GetById(int id) => service.GetByIdAsync(id);

    [HttpPost]
    public async Task<ApiResponse<int>> Create(CreateReviewDto dto)
    {
        var response = await service.CreateAsync(dto);
        await cache.EvictByTagAsync("Review", default);
        return response;
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> Update(int id, CreateReviewDto dto)
    {
        var response = await service.UpdateAsync(id, dto);
        await cache.EvictByTagAsync("Review", default);
        return response;
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> Delete(int id)
    {
        var response = await service.DeleteAsync(id);
        await cache.EvictByTagAsync("Review", default);
        return response;
    }
}
