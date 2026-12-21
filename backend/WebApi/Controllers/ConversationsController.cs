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
public class ConversationsController(IConversationService service) : ControllerBase
{
    [HttpGet]
    public Task<ApiResponse<List<ConversationDto>>> GetAll([FromQuery] ConversationFilter filter) => service.GetAllAsync(filter);

    [HttpGet("{id:int}")]
    public Task<ApiResponse<ConversationDto>> GetById(int id) => service.GetByIdAsync(id);

    [HttpPost]
    public Task<ApiResponse<int>> Create(CreateConversationDto dto) => service.CreateAsync(dto);

    [HttpPut("{id:int}")]
    public Task<ApiResponse<bool>> Update(int id, CreateConversationDto dto) => service.UpdateAsync(id, dto);

    [HttpDelete("{id:int}")]
    public Task<ApiResponse<bool>> Delete(int id) => service.DeleteAsync(id);
}
