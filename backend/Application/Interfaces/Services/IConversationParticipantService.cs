using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IConversationParticipantService
{
    Task<ApiResponse<List<ConversationParticipantDto>>> GetAllAsync(ConversationParticipantFilter filter);
    Task<ApiResponse<ConversationParticipantDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateConversationParticipantDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateConversationParticipantDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
