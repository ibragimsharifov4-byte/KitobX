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
public class UserRatingsController(IUserRatingService service, IOutputCacheStore cache) : ControllerBase
{
    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "UserRating" })]
    [HttpGet]
    public Task<ApiResponse<List<UserRatingDto>>> GetAll([FromQuery] UserRatingFilter filter) => service.GetAllAsync(filter);

    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "UserRating" })]
    [HttpGet("{id:int}")]
    public Task<ApiResponse<UserRatingDto>> GetById(int id) => service.GetByIdAsync(id);

    [HttpPost]
    public async Task<ApiResponse<int>> Create(CreateUserRatingDto dto)
    {
        var response = await service.CreateAsync(dto);
        await cache.EvictByTagAsync("UserRating", default);
        return response;
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> Update(int id, CreateUserRatingDto dto)
    {
        var response = await service.UpdateAsync(id, dto);
        await cache.EvictByTagAsync("UserRating", default);
        return response;
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> Delete(int id)
    {
        var response = await service.DeleteAsync(id);
        await cache.EvictByTagAsync("UserRating", default);
        return response;
    }
}
