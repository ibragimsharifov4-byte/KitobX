using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class UserAddressService(IUserAddressRepository repository) : IUserAddressService
{
    public async Task<ApiResponse<List<UserAddressDto>>> GetAllAsync(UserAddressFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<UserAddressDto>>.Ok(data.Select(x => new UserAddressDto { Id = x.Id, UserId = x.UserId, City = x.City, Street = x.Street, House = x.House, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<UserAddressDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<UserAddressDto>.NotFound()
            : ApiResponse<UserAddressDto>.Ok(new UserAddressDto { Id = x.Id, UserId = x.UserId, City = x.City, Street = x.Street, House = x.House, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateUserAddressDto dto)
    {
        var entity = await repository.AddAsync(new UserAddress { UserId = dto.UserId ?? "", City = dto.City, Street = dto.Street, House = dto.House });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateUserAddressDto dto)
    {
        var ok = await repository.UpdateAsync(new UserAddress { Id = id, UserId = dto.UserId ?? "", City = dto.City, Street = dto.Street, House = dto.House });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
