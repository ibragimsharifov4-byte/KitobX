using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IConversationService
{
    Task<ApiResponse<List<ConversationDto>>> GetAllAsync(ConversationFilter filter);
    Task<ApiResponse<ConversationDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateConversationDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateConversationDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
