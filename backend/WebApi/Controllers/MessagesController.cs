using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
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
public class MessagesController(IMessageService service, Infrastructure.Data.KitobXDbContext db, IHubContext<WebApi.Hubs.ChatHub> hub) : ControllerBase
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
    public async Task<ApiResponse<int>> Create(CreateMessageDto dto)
    {
        var result = await service.CreateAsync(dto);
        if (result.StatusCode < 300)
        {
            var ids = await db.ConversationParticipants.Where(x => x.ConversationId == dto.ConversationId)
                .Select(x => x.UserId).ToListAsync();
            await hub.Clients.Users(ids).SendAsync("changed", dto.ConversationId);
        }
        return result;
    }

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("messages")]
    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> Update(int id, CreateMessageDto dto)
    {
        var result = await service.UpdateAsync(id, dto);
        if (result.StatusCode < 300)
        {
            var message = await service.GetByIdAsync(id);
            if (message.Data != null) await Notify(message.Data.ConversationId, id, message.Data.Text);
        }
        return result;
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> Delete(int id)
    {
        var message = await service.GetByIdAsync(id);
        var result = await service.DeleteAsync(id);
        if (result.StatusCode < 300 && message.Data != null) await Notify(message.Data.ConversationId, id, null);
        return result;
    }

    private async Task Notify(int chat, int id, string? text)
    {
        var users = await db.ConversationParticipants.Where(p => p.ConversationId == chat)
            .Select(p => p.UserId).ToListAsync(HttpContext.RequestAborted);
        await hub.Clients.Users(users).SendAsync("revision", chat, id, text);
    }
}
