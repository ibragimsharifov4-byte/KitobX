using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class MessageAttachmentService(IMessageAttachmentRepository repository) : IMessageAttachmentService
{
    public async Task<ApiResponse<List<MessageAttachmentDto>>> GetAllAsync(MessageAttachmentFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<MessageAttachmentDto>>.Ok(data.Select(x => new MessageAttachmentDto { Id = x.Id, MessageId = x.MessageId, FileUrl = x.FileUrl, FileName = x.FileName, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<MessageAttachmentDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<MessageAttachmentDto>.NotFound()
            : ApiResponse<MessageAttachmentDto>.Ok(new MessageAttachmentDto { Id = x.Id, MessageId = x.MessageId, FileUrl = x.FileUrl, FileName = x.FileName, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateMessageAttachmentDto dto)
    {
        var entity = await repository.AddAsync(new MessageAttachment { MessageId = dto.MessageId, FileUrl = dto.FileUrl, FileName = dto.FileName });
        return entity == null
            ? ApiResponse<int>.Fail(403, "Forbidden")
            : ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateMessageAttachmentDto dto)
    {
        var ok = await repository.UpdateAsync(new MessageAttachment { Id = id, MessageId = dto.MessageId, FileUrl = dto.FileUrl, FileName = dto.FileName });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
