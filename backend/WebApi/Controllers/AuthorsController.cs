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
public class AuthorsController(IAuthorService service, IOutputCacheStore cache) : ControllerBase
{
    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "Author" })]
    [HttpGet]
    public Task<ApiResponse<List<AuthorDto>>> GetAll([FromQuery] AuthorFilter filter) => service.GetAllAsync(filter);

    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "Author" })]
    [HttpGet("{id:int}")]
    public Task<ApiResponse<AuthorDto>> GetById(int id) => service.GetByIdAsync(id);

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ApiResponse<int>> Create(CreateAuthorDto dto)
    {
        var response = await service.CreateAsync(dto);
        await cache.EvictByTagAsync("Author", default);
        return response;
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> Update(int id, CreateAuthorDto dto)
    {
        var response = await service.UpdateAsync(id, dto);
        await cache.EvictByTagAsync("Author", default);
        return response;
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> Delete(int id)
    {
        var response = await service.DeleteAsync(id);
        await cache.EvictByTagAsync("Author", default);
        return response;
    }
}
