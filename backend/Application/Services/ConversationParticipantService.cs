using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class ConversationParticipantService(IConversationParticipantRepository repository) : IConversationParticipantService
{
    public async Task<ApiResponse<List<ConversationParticipantDto>>> GetAllAsync(ConversationParticipantFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<ConversationParticipantDto>>.Ok(data.Select(x => new ConversationParticipantDto { Id = x.Id, ConversationId = x.ConversationId, UserId = x.UserId, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<ConversationParticipantDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<ConversationParticipantDto>.NotFound()
            : ApiResponse<ConversationParticipantDto>.Ok(new ConversationParticipantDto { Id = x.Id, ConversationId = x.ConversationId, UserId = x.UserId, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateConversationParticipantDto dto)
    {
        var entity = await repository.AddAsync(new ConversationParticipant { ConversationId = dto.ConversationId, UserId = dto.UserId });
        return entity == null
            ? ApiResponse<int>.Fail(403, "Forbidden")
            : ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateConversationParticipantDto dto)
    {
        var ok = await repository.UpdateAsync(new ConversationParticipant { Id = id, ConversationId = dto.ConversationId, UserId = dto.UserId });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
