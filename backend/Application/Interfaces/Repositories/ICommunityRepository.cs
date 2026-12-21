using Application.DTOs;
using Application.Responses;
namespace Application.Interfaces.Repositories;

public interface ICommunityRepository
{
    Task Visit(Guid visitor);
    Task<ApiResponse<object>> Me();
    Task<ApiResponse<bool>> Edit(ProfileDto data);
    Task<ApiResponse<object>> Reader(string id);
    Task<ApiResponse<bool>> Wish(WishDto data);
    Task<ApiResponse<bool>> Remove(int id);
    Task<ApiResponse<object>> Activity();
    Task<ApiResponse<bool>> Seen(int id);
    Task<ApiResponse<bool>> Read(int chat, int last);
    Task<ApiResponse<object>> Dashboard(PaginationFilter? page, CancellationToken ct, string? search);
    Task<ApiResponse<bool>> Warn(string id, WarningDto data);
    Task<ApiResponse<bool>> Lock(string id, bool locked);
    Task<ApiResponse<bool>> Resolve(int id);
    Task<ApiResponse<bool>> Close(int id);
}
