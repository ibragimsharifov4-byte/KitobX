using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IMessageRepository
{
    Task<List<Message>> GetAllAsync(MessageFilter filter);
    Task<Message?> GetByIdAsync(int id);
    Task<Message?> AddAsync(Message entity);
    Task<bool> UpdateAsync(Message entity);
    Task<bool> DeleteAsync(int id);
}
