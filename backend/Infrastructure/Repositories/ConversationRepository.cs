using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ConversationRepository(KitobXDbContext db, CurrentUser user) : IConversationRepository
{
    public Task<List<Conversation>> GetAllAsync(ConversationFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.Conversations.AsNoTracking().Where(x => admin || db.ConversationParticipants.Any(p => p.ConversationId == x.Id && p.UserId == me));
        if (!string.IsNullOrWhiteSpace(filter.Title)) query = query.Where(x => EF.Functions.ILike(x.Title, $"%{filter.Title}%"));
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Conversation?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.Conversations.AsNoTracking().Where(x => admin || db.ConversationParticipants.Any(p => p.ConversationId == x.Id && p.UserId == me)).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Conversation> AddAsync(Conversation entity)
    {
        db.ConversationParticipants.Add(new ConversationParticipant { Conversation = entity, UserId = user.Id });
        db.Conversations.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(Conversation entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.Conversations.Where(x => admin || db.ConversationParticipants.Any(p => p.ConversationId == x.Id && p.UserId == me)).AnyAsync(x => x.Id == entity.Id)) return false;
        db.Conversations.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.Conversations.Where(x => admin || db.ConversationParticipants.Any(p => p.ConversationId == x.Id && p.UserId == me)).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
