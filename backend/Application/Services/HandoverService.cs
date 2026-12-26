using Application.DTOs;
using Application.Responses;
using Application.Interfaces.Services;
using Application.Interfaces.Repositories;
namespace Application.Services;

public class HandoverService(IHandoverRepository repository) : IHandoverService
{
    public Task<ApiResponse<object>> History(PaginationFilter? page, CancellationToken ct, int? conversationId) => repository.History(page, ct, conversationId);
    public Task<ApiResponse<int>> Start(StartDto data) => repository.Start(data);
    public Task<ApiResponse<bool>> Reply(int id, bool confirm, int? offeredId) => repository.Reply(id, confirm, offeredId);
    public Task<ApiResponse<bool>> Review(int id, RatingDto data)
    {
        if (data.Score is < 1 or > 5 || data.Comment.Length > 500)
            return Task.FromResult(ApiResponse<bool>.Fail(400, "Нужна подтверждённая передача и оценка от 1 до 5"));
        return repository.Review(id, data);
    }
}
