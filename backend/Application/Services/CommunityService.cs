using Application.DTOs;
using Application.Responses;
using Application.Interfaces.Services;
using Application.Interfaces.Repositories;
namespace Application.Services;

public class CommunityService(ICommunityRepository repository) : ICommunityService
{
    public Task Visit(Guid visitor) => repository.Visit(visitor);
    public Task<ApiResponse<object>> Me() => repository.Me();
    public Task<ApiResponse<bool>> Edit(ProfileDto data)
    {
        if (string.IsNullOrWhiteSpace(data.Name) || data.Name.Length > 70 || data.Bio.Length > 500 ||
            data.City.Length > 80 || (data.AvatarUrl != "" && (!data.AvatarUrl.StartsWith("/uploads/") || !ImageLink.Valid(data.AvatarUrl))))
            return Task.FromResult(ApiResponse<bool>.Fail(400, "Проверь поля профиля"));
        return repository.Edit(data);
    }
    public Task<ApiResponse<object>> Reader(string id) => repository.Reader(id);
    public Task<ApiResponse<bool>> Wish(WishDto data)
    {
        if (data.Title.Trim().Length is < 2 or > 150)
            return Task.FromResult(ApiResponse<bool>.Fail(400, "Введи название книги"));
        return repository.Wish(data);
    }
    public Task<ApiResponse<bool>> Remove(int id) => repository.Remove(id);
    public Task<ApiResponse<object>> Activity() => repository.Activity();
    public Task<ApiResponse<bool>> Seen(int id) => repository.Seen(id);
    public Task<ApiResponse<bool>> Read(int chat, int last) => repository.Read(chat, last);
    public Task<ApiResponse<object>> Dashboard(PaginationFilter? page, CancellationToken ct, string? search) => repository.Dashboard(page, ct, search);
    public Task<ApiResponse<bool>> Warn(string id, WarningDto data) => repository.Warn(id, data);
    public Task<ApiResponse<bool>> Lock(string id, bool locked) => repository.Lock(id, locked);
    public Task<ApiResponse<bool>> Resolve(int id) => repository.Resolve(id);
    public Task<ApiResponse<bool>> Close(int id) => repository.Close(id);
}
