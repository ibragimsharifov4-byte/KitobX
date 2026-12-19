using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class UserProfileService(IUserProfileRepository repository) : IUserProfileService
{
    public async Task<ApiResponse<List<UserProfileDto>>> GetAllAsync(UserProfileFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<UserProfileDto>>.Ok(data.Select(x => new UserProfileDto { Id = x.Id, UserId = x.UserId, Bio = x.Bio, City = x.City, AvatarUrl = x.AvatarUrl, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<UserProfileDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<UserProfileDto>.NotFound()
            : ApiResponse<UserProfileDto>.Ok(new UserProfileDto { Id = x.Id, UserId = x.UserId, Bio = x.Bio, City = x.City, AvatarUrl = x.AvatarUrl, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateUserProfileDto dto)
    {
        var entity = await repository.AddAsync(new UserProfile { UserId = dto.UserId ?? "", Bio = dto.Bio, City = dto.City, AvatarUrl = dto.AvatarUrl });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateUserProfileDto dto)
    {
        var ok = await repository.UpdateAsync(new UserProfile { Id = id, UserId = dto.UserId ?? "", Bio = dto.Bio, City = dto.City, AvatarUrl = dto.AvatarUrl });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
