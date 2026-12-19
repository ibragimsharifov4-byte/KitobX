using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IConversationRepository
{
    Task<List<Conversation>> GetAllAsync(ConversationFilter filter);
    Task<Conversation?> GetByIdAsync(int id);
    Task<Conversation> AddAsync(Conversation entity);
    Task<bool> UpdateAsync(Conversation entity);
    Task<bool> DeleteAsync(int id);
}
