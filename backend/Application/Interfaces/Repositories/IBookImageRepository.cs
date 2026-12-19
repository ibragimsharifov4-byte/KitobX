using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IBookImageRepository
{
    Task<List<BookImage>> GetAllAsync(BookImageFilter filter);
    Task<BookImage?> GetByIdAsync(int id);
    Task<BookImage?> AddAsync(BookImage entity);
    Task<bool> UpdateAsync(BookImage entity);
    Task<bool> DeleteAsync(int id);
}
