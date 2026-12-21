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
public class BooksController(IBookService service, IOutputCacheStore cache) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("languages")]
    public Task<ApiResponse<List<string>>> Languages(CancellationToken ct) => service.Languages(ct);

    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "Book" }, VaryByQueryKeys = new[] { "*" })]
    [HttpGet("page")]
    public async Task<ApiResponse<PagedResponse<BookDto>>> Page([FromQuery] BookFilter filter, [FromQuery] PaginationFilter page, CancellationToken ct) =>
        ApiResponse<PagedResponse<BookDto>>.Ok(await service.PageAsync(filter, page, ct));

    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "Book" })]
    [HttpGet]
    public Task<ApiResponse<List<BookDto>>> GetAll([FromQuery] BookFilter filter) => service.GetAllAsync(filter);

    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "Book" })]
    [HttpGet("{id:int}")]
    public Task<ApiResponse<BookDto>> GetById(int id) => service.GetByIdAsync(id);

    [HttpPost]
    public async Task<ApiResponse<int>> Create(CreateBookDto dto)
    {
        var response = await service.CreateAsync(dto);
        await cache.EvictByTagAsync("Book", default);
        return response;
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> Update(int id, CreateBookDto dto)
    {
        var response = await service.UpdateAsync(id, dto);
        await cache.EvictByTagAsync("Book", default);
        return response;
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> Delete(int id)
    {
        var response = await service.DeleteAsync(id);
        await cache.EvictByTagAsync("Book", default);
        return response;
    }
}
