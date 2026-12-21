using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IMessageService
{
    Task<PagedResponse<MessageDto>> PageAsync(MessageFilter filter, PaginationFilter page, CancellationToken ct);
    Task<ApiResponse<List<MessageDto>>> GetAllAsync(MessageFilter filter);
    Task<ApiResponse<MessageDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateMessageDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateMessageDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
