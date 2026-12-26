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
public class CategoriesController(ICategoryService service, IOutputCacheStore cache, ReferenceCache shared) : ControllerBase
{

    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "Category" })]
    [HttpGet]
    public Task<ApiResponse<List<CategoryDto>>> GetAll([FromQuery] CategoryFilter filter) => Request.Query.Count > 0 ? service.GetAllAsync(filter) : shared.Read("kitobx:Categories", () => service.GetAllAsync(filter));

    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "Category" })]
    [HttpGet("{id:int}")]
    public Task<ApiResponse<CategoryDto>> GetById(int id) => service.GetByIdAsync(id);

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ApiResponse<int>> Create(CreateCategoryDto dto)
    {
        var response = await service.CreateAsync(dto);
        await shared.Clear("kitobx:Categories");
        await cache.EvictByTagAsync("Category", default);
        return response;
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> Update(int id, CreateCategoryDto dto)
    {
        var response = await service.UpdateAsync(id, dto);
        await shared.Clear("kitobx:Categories");
        await cache.EvictByTagAsync("Category", default);
        return response;
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> Delete(int id)
    {
        var response = await service.DeleteAsync(id);
        await shared.Clear("kitobx:Categories");
        await cache.EvictByTagAsync("Category", default);
        return response;
    }
}
