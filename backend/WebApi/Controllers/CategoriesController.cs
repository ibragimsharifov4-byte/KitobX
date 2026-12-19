using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Application.DTOs;
using Application.Interfaces.Services;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriesController(ICategoryService service, IOutputCacheStore cache, KitobXDbContext db) : ControllerBase
{
    private async Task<bool> ValidName(CreateCategoryDto dto, int id = 0)
    {
        dto.Name = dto.Name.Trim();
        if (dto.Name.Length is < 1 or > 80) return false;
        var names = await db.Categories.Where(x => x.Id != id).Select(x => x.Name).ToListAsync();
        return !names.Any(n => string.Equals(n.Trim(), dto.Name, StringComparison.OrdinalIgnoreCase));
    }

    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "Category" })]
    [HttpGet]
    public Task<ApiResponse<List<CategoryDto>>> GetAll([FromQuery] CategoryFilter filter) => service.GetAllAsync(filter);

    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "Category" })]
    [HttpGet("{id:int}")]
    public Task<ApiResponse<CategoryDto>> GetById(int id) => service.GetByIdAsync(id);

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ApiResponse<int>> Create(CreateCategoryDto dto)
    {
        if (!await ValidName(dto)) return ApiResponse<int>.Fail(400, "Укажи уникальное название до 80 символов");
        var response = await service.CreateAsync(dto);
        await cache.EvictByTagAsync("Category", default);
        return response;
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> Update(int id, CreateCategoryDto dto)
    {
        if (!await ValidName(dto, id)) return ApiResponse<bool>.Fail(400, "Укажи уникальное название до 80 символов");
        var response = await service.UpdateAsync(id, dto);
        await cache.EvictByTagAsync("Category", default);
        return response;
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> Delete(int id)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"""SELECT "Id" FROM "Categories" WHERE "Id" = {id} FOR UPDATE""");
        if (await db.Books.AnyAsync(x => x.CategoryId == id))
            return ApiResponse<bool>.Fail(409, "В категории есть книги. Сначала перенеси их в другую категорию.");
        var response = await service.DeleteAsync(id);
        await tx.CommitAsync();
        await cache.EvictByTagAsync("Category", default);
        return response;
    }
}
