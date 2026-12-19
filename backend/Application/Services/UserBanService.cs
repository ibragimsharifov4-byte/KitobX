using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class UserBanService(IUserBanRepository repository) : IUserBanService
{
    public async Task<ApiResponse<List<UserBanDto>>> GetAllAsync(UserBanFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<UserBanDto>>.Ok(data.Select(x => new UserBanDto { Id = x.Id, UserId = x.UserId, Reason = x.Reason, Days = x.Days, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<UserBanDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<UserBanDto>.NotFound()
            : ApiResponse<UserBanDto>.Ok(new UserBanDto { Id = x.Id, UserId = x.UserId, Reason = x.Reason, Days = x.Days, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateUserBanDto dto)
    {
        var entity = await repository.AddAsync(new UserBan { UserId = dto.UserId, Reason = dto.Reason, Days = dto.Days });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateUserBanDto dto)
    {
        var ok = await repository.UpdateAsync(new UserBan { Id = id, UserId = dto.UserId, Reason = dto.Reason, Days = dto.Days });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
