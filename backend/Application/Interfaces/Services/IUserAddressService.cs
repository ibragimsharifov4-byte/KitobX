using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IUserAddressService
{
    Task<ApiResponse<List<UserAddressDto>>> GetAllAsync(UserAddressFilter filter);
    Task<ApiResponse<UserAddressDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateUserAddressDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateUserAddressDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
