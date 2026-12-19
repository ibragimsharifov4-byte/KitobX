using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IBookLikeRepository
{
    Task<List<BookLike>> GetAllAsync(BookLikeFilter filter);
    Task<BookLike?> GetByIdAsync(int id);
    Task<BookLike> AddAsync(BookLike entity);
    Task<bool> UpdateAsync(BookLike entity);
    Task<bool> DeleteAsync(int id);
}
