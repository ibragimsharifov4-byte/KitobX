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
public class BookLikesController(IBookLikeService service) : ControllerBase
{
    [HttpGet]
    public Task<ApiResponse<List<BookLikeDto>>> GetAll([FromQuery] BookLikeFilter filter) => service.GetAllAsync(filter);

    [HttpGet("{id:int}")]
    public Task<ApiResponse<BookLikeDto>> GetById(int id) => service.GetByIdAsync(id);

    [HttpPost]
    public Task<ApiResponse<int>> Create(CreateBookLikeDto dto) => service.CreateAsync(dto);

    [HttpPut("{id:int}")]
    public Task<ApiResponse<bool>> Update(int id, CreateBookLikeDto dto) => service.UpdateAsync(id, dto);

    [HttpDelete("{id:int}")]
    public Task<ApiResponse<bool>> Delete(int id) => service.DeleteAsync(id);
}
