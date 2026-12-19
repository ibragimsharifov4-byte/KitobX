using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IGenreRepository
{
    Task<List<Genre>> GetAllAsync(GenreFilter filter);
    Task<Genre?> GetByIdAsync(int id);
    Task<Genre> AddAsync(Genre entity);
    Task<bool> UpdateAsync(Genre entity);
    Task<bool> DeleteAsync(int id);
}
