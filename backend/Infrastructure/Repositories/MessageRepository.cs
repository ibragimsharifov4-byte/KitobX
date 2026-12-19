using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MessageRepository(KitobXDbContext db, CurrentUser user) : IMessageRepository
{
    public Task<List<Message>> GetAllAsync(MessageFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.Messages.AsNoTracking().Where(x => admin || db.ConversationParticipants.Any(p => p.ConversationId == x.ConversationId && p.UserId == me));
        if (filter.ConversationId != null) query = query.Where(x => x.ConversationId == filter.ConversationId);
        if (filter.SenderId != null) query = query.Where(x => x.SenderId == filter.SenderId);
        if (!string.IsNullOrWhiteSpace(filter.Text)) query = query.Where(x => EF.Functions.ILike(x.Text, $"%{filter.Text}%"));
        if (filter.Type != null) query = query.Where(x => x.Type == filter.Type);
        if (filter.IsRead != null) query = query.Where(x => x.IsRead == filter.IsRead);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Message?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.Messages.AsNoTracking().Where(x => admin || db.ConversationParticipants.Any(p => p.ConversationId == x.ConversationId && p.UserId == me)).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Message?> AddAsync(Message entity)
    {
        var me = user.Id;
        if (!user.IsAdmin || entity.SenderId == "") entity.SenderId = user.Id;
        if (!user.IsAdmin && !(await db.ConversationParticipants.AnyAsync(p => p.ConversationId == entity.ConversationId && p.UserId == me))) return null;
        if (entity.Type != Domain.Enums.MessageType.Text || string.IsNullOrWhiteSpace(entity.Text)) return null;
        entity.IsRead = false;
        db.Messages.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Message entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.Messages.Where(x => admin || x.SenderId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        db.Messages.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.SenderId).IsModified = false;
        db.Entry(entity).Property(x => x.ConversationId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.Messages.Where(x => admin || x.SenderId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
