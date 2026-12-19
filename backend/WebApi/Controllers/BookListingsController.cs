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
public class BookListingsController(IBookListingService service, IOutputCacheStore cache) : ControllerBase
{
    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "BookListing" })]
    [HttpGet]
    public Task<ApiResponse<List<BookListingDto>>> GetAll([FromQuery] BookListingFilter filter) => service.GetAllAsync(filter);

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public Task<ApiResponse<BookListingDto>> GetById(int id) => service.GetByIdAsync(id);

    [AllowAnonymous]
    [HttpPost("{id:int}/view")]
    public async Task<ApiResponse<bool>> AddView(int id)
    {
        var response = await service.AddViewAsync(id);
        await cache.EvictByTagAsync("BookListing", default);
        return response;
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
