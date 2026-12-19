using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IModerationActionService
{
    Task<ApiResponse<List<ModerationActionDto>>> GetAllAsync(ModerationActionFilter filter);
    Task<ApiResponse<ModerationActionDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateModerationActionDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateModerationActionDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
