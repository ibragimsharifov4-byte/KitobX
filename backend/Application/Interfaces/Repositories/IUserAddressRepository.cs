using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IUserAddressRepository
{
    Task<List<UserAddress>> GetAllAsync(UserAddressFilter filter);
    Task<UserAddress?> GetByIdAsync(int id);
    Task<UserAddress> AddAsync(UserAddress entity);
    Task<bool> UpdateAsync(UserAddress entity);
    Task<bool> DeleteAsync(int id);
}
