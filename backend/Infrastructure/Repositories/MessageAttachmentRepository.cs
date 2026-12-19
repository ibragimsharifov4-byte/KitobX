using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MessageAttachmentRepository(KitobXDbContext db, CurrentUser user) : IMessageAttachmentRepository
{
    public Task<List<MessageAttachment>> GetAllAsync(MessageAttachmentFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.MessageAttachments.AsNoTracking().Where(x => admin || db.ConversationParticipants.Any(p => p.ConversationId == x.Message.ConversationId && p.UserId == me));
        if (filter.MessageId != null) query = query.Where(x => x.MessageId == filter.MessageId);
        if (!string.IsNullOrWhiteSpace(filter.FileUrl)) query = query.Where(x => EF.Functions.ILike(x.FileUrl, $"%{filter.FileUrl}%"));
        if (!string.IsNullOrWhiteSpace(filter.FileName)) query = query.Where(x => EF.Functions.ILike(x.FileName, $"%{filter.FileName}%"));
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<MessageAttachment?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.MessageAttachments.AsNoTracking().Where(x => admin || db.ConversationParticipants.Any(p => p.ConversationId == x.Message.ConversationId && p.UserId == me)).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<MessageAttachment?> AddAsync(MessageAttachment entity)
    {
        var me = user.Id;
        if (!user.IsAdmin && !(await db.Messages.AnyAsync(m => m.Id == entity.MessageId && m.SenderId == me))) return null;
        db.MessageAttachments.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(MessageAttachment entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.MessageAttachments.Where(x => admin || x.Message.SenderId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        db.MessageAttachments.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.MessageId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.MessageAttachments.Where(x => admin || x.Message.SenderId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
