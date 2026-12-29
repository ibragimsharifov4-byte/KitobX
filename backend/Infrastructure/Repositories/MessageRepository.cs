using Application.Responses;
using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MessageRepository(KitobXDbContext db, CurrentUser user) : IMessageRepository
{
    private IQueryable<Message> Query(MessageFilter filter)
    {
        var me = user.Id;
        var query = db.Messages.AsNoTracking().Where(x => db.ConversationParticipants.Any(p => p.ConversationId == x.ConversationId && p.UserId == me));
        if (filter.ConversationId != null) query = query.Where(x => x.ConversationId == filter.ConversationId);
        if (filter.SenderId != null) query = query.Where(x => x.SenderId == filter.SenderId);
        if (!string.IsNullOrWhiteSpace(filter.Text)) query = query.Where(x => EF.Functions.ILike(x.Text, $"%{filter.Text}%"));
        if (filter.Type != null) query = query.Where(x => x.Type == filter.Type);
        if (filter.IsRead != null) query = query.Where(x => x.IsRead == filter.IsRead);
        if (filter.AfterId != null) query = query.Where(m => m.Id > filter.AfterId);
        if (filter.BeforeId != null) query = query.Where(m => m.Id < filter.BeforeId);
        return query;
    }

    public Task<PagedResponse<MessageDto>> PageAsync(MessageFilter filter, PaginationFilter page, CancellationToken ct)
    {
        var query = Query(filter);
        return (filter.AfterId != null ? query.OrderBy(m => m.Id) : query.OrderByDescending(m => m.Id)).Select(x => new MessageDto { Id = x.Id,
            ConversationId = x.ConversationId,
            SenderId = x.SenderId,
            Text = x.Text,
            Type = x.Type,
            IsRead = x.IsRead,
            CreatedAt = x.CreatedAt }).PageAsync(page, ct);
    }

    public Task<List<Message>> GetAllAsync(MessageFilter filter)
    {
        return Query(filter).OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Message?> GetByIdAsync(int id)
    {
        var me = user.Id;
        return db.Messages.AsNoTracking().Where(x => db.ConversationParticipants.Any(p => p.ConversationId == x.ConversationId && p.UserId == me)).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Message?> AddAsync(Message entity)
    {
        var me = user.Id;
        entity.SenderId = user.Id;
        if (!(await db.ConversationParticipants.AnyAsync(p => p.ConversationId == entity.ConversationId && p.UserId == me))) return null;
        if (entity.Type != Domain.Enums.MessageType.Text || string.IsNullOrWhiteSpace(entity.Text)) return null;
        entity.IsRead = false;
        db.Messages.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Message entity)
    {
        var me = user.Id;
        if (!await db.Messages.Where(x => x.SenderId == me && db.ConversationParticipants.Any(p => p.ConversationId == x.ConversationId && p.UserId == me)).AnyAsync(x => x.Id == entity.Id)) return false;
        if (string.IsNullOrWhiteSpace(entity.Text) || entity.Type != Domain.Enums.MessageType.Text || !await db.Messages.AnyAsync(x => x.Id == entity.Id && x.Type == Domain.Enums.MessageType.Text)) return false;
        db.Messages.Update(entity);
        db.Entry(entity).Property(x => x.IsRead).IsModified = false;
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.SenderId).IsModified = false;
        db.Entry(entity).Property(x => x.ConversationId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        return await db.Messages.Where(x => x.SenderId == me && db.ConversationParticipants.Any(p => p.ConversationId == x.ConversationId && p.UserId == me)).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
