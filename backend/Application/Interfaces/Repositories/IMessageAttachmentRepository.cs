using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IMessageAttachmentRepository
{
    Task<List<MessageAttachment>> GetAllAsync(MessageAttachmentFilter filter);
    Task<MessageAttachment?> GetByIdAsync(int id);
    Task<MessageAttachment?> AddAsync(MessageAttachment entity);
    Task<bool> UpdateAsync(MessageAttachment entity);
    Task<bool> DeleteAsync(int id);
}
