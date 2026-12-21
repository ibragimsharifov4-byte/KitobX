using Microsoft.Extensions.Caching.Memory;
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
public class BookListingsController(IBookListingService service, IOutputCacheStore cache, Microsoft.Extensions.Caching.Memory.IMemoryCache views) : ControllerBase
{
    private static readonly SemaphoreSlim[] ViewLocks = Enumerable.Range(0, 64).Select(_ => new SemaphoreSlim(1)).ToArray();

    [AllowAnonymous]
    [HttpGet("page")]
    public async Task<ApiResponse<PagedResponse<BookListingDto>>> Page([FromQuery] BookListingFilter filter, [FromQuery] PaginationFilter page, CancellationToken ct) =>
        ApiResponse<PagedResponse<BookListingDto>>.Ok(await service.PageAsync(filter, page, ct));

    [AllowAnonymous]
    [HttpGet]
    public Task<ApiResponse<List<BookListingDto>>> GetAll([FromQuery] BookListingFilter filter) => service.GetAllAsync(filter);

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public Task<ApiResponse<BookListingDto>> GetById(int id) => service.GetByIdAsync(id);

    [AllowAnonymous]
    [HttpPost("{id:int}/view")]
    public async Task<ApiResponse<bool>> AddView(int id)
    {
        var visitor = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ??
            Request.Cookies["kitobx-visitor"] ?? HttpContext.Connection.RemoteIpAddress?.ToString();
        var key = $"view:{id}:{visitor}";
        var gate = ViewLocks[(uint)key.GetHashCode() % ViewLocks.Length];
        await gate.WaitAsync(HttpContext.RequestAborted);
        try
        {
            if (views.TryGetValue(key, out _)) return ApiResponse<bool>.Ok(true);
            var response = await service.AddViewAsync(id);
            if (response.StatusCode == 200) views.Set(key, true, TimeSpan.FromMinutes(30));
            return response;
        }
        finally { gate.Release(); }
    }

    [HttpPost]
    public async Task<ApiResponse<int>> Create(CreateBookListingDto dto)
    {
        var response = await service.CreateAsync(dto);
        await cache.EvictByTagAsync("BookListing", default);
        return response;
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> Update(int id, CreateBookListingDto dto)
    {
        var response = await service.UpdateAsync(id, dto);
        await cache.EvictByTagAsync("BookListing", default);
        return response;
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> Delete(int id)
    {
        var response = await service.DeleteAsync(id);
        await cache.EvictByTagAsync("BookListing", default);
        return response;
    }
}
