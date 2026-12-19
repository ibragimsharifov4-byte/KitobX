using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IBookViewRepository
{
    Task<List<BookView>> GetAllAsync(BookViewFilter filter);
    Task<BookView?> GetByIdAsync(int id);
    Task<BookView> AddAsync(BookView entity);
    Task<bool> UpdateAsync(BookView entity);
    Task<bool> DeleteAsync(int id);
}
