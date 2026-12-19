using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IAuthorRepository
{
    Task<List<Author>> GetAllAsync(AuthorFilter filter);
    Task<Author?> GetByIdAsync(int id);
    Task<Author> AddAsync(Author entity);
    Task<bool> UpdateAsync(Author entity);
    Task<bool> DeleteAsync(int id);
}
