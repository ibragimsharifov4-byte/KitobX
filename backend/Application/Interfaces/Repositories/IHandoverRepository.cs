using Application.DTOs;
using Application.Responses;
namespace Application.Interfaces.Repositories;

public interface IHandoverRepository
{
    Task<ApiResponse<object>> History(PaginationFilter? page, CancellationToken ct, int? conversationId);
    Task<ApiResponse<int>> Start(StartDto data);
    Task<ApiResponse<bool>> Reply(int id, bool confirm, int? offeredId);
    Task<ApiResponse<bool>> Review(int id, RatingDto data);
}
