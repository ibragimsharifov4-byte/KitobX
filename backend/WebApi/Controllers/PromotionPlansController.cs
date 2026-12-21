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
public class PromotionPlansController(IPromotionPlanService service, IOutputCacheStore cache) : ControllerBase
{
    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "PromotionPlan" })]
    [HttpGet]
    public Task<ApiResponse<List<PromotionPlanDto>>> GetAll([FromQuery] PromotionPlanFilter filter) => service.GetAllAsync(filter);

    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "PromotionPlan" })]
    [HttpGet("{id:int}")]
    public Task<ApiResponse<PromotionPlanDto>> GetById(int id) => service.GetByIdAsync(id);

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ApiResponse<int>> Create(CreatePromotionPlanDto dto)
    {
        var response = await service.CreateAsync(dto);
        await cache.EvictByTagAsync("PromotionPlan", default);
        return response;
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> Update(int id, CreatePromotionPlanDto dto)
    {
        var response = await service.UpdateAsync(id, dto);
        await cache.EvictByTagAsync("PromotionPlan", default);
        return response;
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> Delete(int id)
    {
        var response = await service.DeleteAsync(id);
        await cache.EvictByTagAsync("PromotionPlan", default);
        return response;
    }
}
