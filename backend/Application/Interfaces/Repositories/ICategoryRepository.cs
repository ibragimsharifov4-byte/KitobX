using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<bool> NameExists(string name, int exceptId);
    Task<List<Category>> GetAllAsync(CategoryFilter filter);
    Task<Category?> GetByIdAsync(int id);
    Task<Category> AddAsync(Category entity);
    Task<bool> UpdateAsync(Category entity);
    Task<bool> DeleteAsync(int id);
}
