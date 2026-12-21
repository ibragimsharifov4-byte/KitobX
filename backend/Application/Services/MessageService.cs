using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class MessageService(IMessageRepository repository) : IMessageService
{
    public Task<PagedResponse<MessageDto>> PageAsync(MessageFilter filter, PaginationFilter page, CancellationToken ct) => repository.PageAsync(filter, page, ct);

    public async Task<ApiResponse<List<MessageDto>>> GetAllAsync(MessageFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<MessageDto>>.Ok(data.Select(x => new MessageDto { Id = x.Id, ConversationId = x.ConversationId, SenderId = x.SenderId, Text = x.Text, Type = x.Type, IsRead = x.IsRead, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<MessageDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<MessageDto>.NotFound()
            : ApiResponse<MessageDto>.Ok(new MessageDto { Id = x.Id, ConversationId = x.ConversationId, SenderId = x.SenderId, Text = x.Text, Type = x.Type, IsRead = x.IsRead, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateMessageDto dto)
    {
        var entity = await repository.AddAsync(new Message { ConversationId = dto.ConversationId, SenderId = dto.SenderId ?? "", Text = dto.Text, Type = dto.Type, IsRead = dto.IsRead });
        return entity == null
            ? ApiResponse<int>.Fail(403, "Forbidden")
            : ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateMessageDto dto)
    {
        var ok = await repository.UpdateAsync(new Message { Id = id, ConversationId = dto.ConversationId, SenderId = dto.SenderId ?? "", Text = dto.Text, Type = dto.Type, IsRead = dto.IsRead });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
