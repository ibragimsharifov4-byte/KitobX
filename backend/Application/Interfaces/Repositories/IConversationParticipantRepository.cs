using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IConversationParticipantRepository
{
    Task<List<ConversationParticipant>> GetAllAsync(ConversationParticipantFilter filter);
    Task<ConversationParticipant?> GetByIdAsync(int id);
    Task<ConversationParticipant?> AddAsync(ConversationParticipant entity);
    Task<bool> UpdateAsync(ConversationParticipant entity);
    Task<bool> DeleteAsync(int id);
}
