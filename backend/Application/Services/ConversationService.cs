using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class ConversationService(IConversationRepository repository) : IConversationService
{
    public async Task<ApiResponse<List<ConversationDto>>> GetAllAsync(ConversationFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<ConversationDto>>.Ok(data.Select(x => new ConversationDto { Id = x.Id, Title = x.Title, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<ConversationDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<ConversationDto>.NotFound()
            : ApiResponse<ConversationDto>.Ok(new ConversationDto { Id = x.Id, Title = x.Title, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateConversationDto dto)
    {
        var entity = await repository.AddAsync(new Conversation { Title = dto.Title });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateConversationDto dto)
    {
        var ok = await repository.UpdateAsync(new Conversation { Id = id, Title = dto.Title });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
