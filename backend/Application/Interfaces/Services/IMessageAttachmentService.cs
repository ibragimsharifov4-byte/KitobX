using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IMessageAttachmentService
{
    Task<ApiResponse<List<MessageAttachmentDto>>> GetAllAsync(MessageAttachmentFilter filter);
    Task<ApiResponse<MessageAttachmentDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateMessageAttachmentDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateMessageAttachmentDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
