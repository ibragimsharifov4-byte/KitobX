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
public class MessagesController(IMessageService service) : ControllerBase
{
    [HttpGet("page")]
    public async Task<ApiResponse<PagedResponse<MessageDto>>> Page([FromQuery] MessageFilter filter, [FromQuery] PaginationFilter page, CancellationToken ct) =>
        ApiResponse<PagedResponse<MessageDto>>.Ok(await service.PageAsync(filter, page, ct));

    [HttpGet]
    public Task<ApiResponse<List<MessageDto>>> GetAll([FromQuery] MessageFilter filter) => service.GetAllAsync(filter);

    [HttpGet("{id:int}")]
    public Task<ApiResponse<MessageDto>> GetById(int id) => service.GetByIdAsync(id);

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("messages")]
    [HttpPost]
    public Task<ApiResponse<int>> Create(CreateMessageDto dto) => service.CreateAsync(dto);

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("messages")]
    [HttpPut("{id:int}")]
    public Task<ApiResponse<bool>> Update(int id, CreateMessageDto dto) => service.UpdateAsync(id, dto);

    [HttpDelete("{id:int}")]
    public Task<ApiResponse<bool>> Delete(int id) => service.DeleteAsync(id);
}
