using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IBookAuthorRepository
{
    Task<List<BookAuthor>> GetAllAsync(BookAuthorFilter filter);
    Task<BookAuthor?> GetByIdAsync(int id);
    Task<BookAuthor> AddAsync(BookAuthor entity);
    Task<bool> UpdateAsync(BookAuthor entity);
    Task<bool> DeleteAsync(int id);
}
