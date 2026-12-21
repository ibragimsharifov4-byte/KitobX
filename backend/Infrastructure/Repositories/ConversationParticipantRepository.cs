using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ConversationParticipantRepository(KitobXDbContext db, CurrentUser user) : IConversationParticipantRepository
{
    public Task<List<ConversationParticipant>> GetAllAsync(ConversationParticipantFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.ConversationParticipants.AsNoTracking().Where(x => admin || db.ConversationParticipants.Any(p => p.ConversationId == x.ConversationId && p.UserId == me));
        if (filter.ConversationId != null) query = query.Where(x => x.ConversationId == filter.ConversationId);
        if (filter.UserId != null) query = query.Where(x => x.UserId == filter.UserId);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<ConversationParticipant?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.ConversationParticipants.AsNoTracking().Where(x => admin || db.ConversationParticipants.Any(p => p.ConversationId == x.ConversationId && p.UserId == me)).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<ConversationParticipant?> AddAsync(ConversationParticipant entity)
    {
        var me = user.Id;
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(23, {entity.ConversationId})");
        if (!user.IsAdmin && !(await db.ConversationParticipants.AnyAsync(p => p.ConversationId == entity.ConversationId && p.UserId == me))) return null;
        if (await db.ConversationParticipants.CountAsync(x => x.ConversationId == entity.ConversationId) >= 2 ||
            await db.ConversationParticipants.AnyAsync(x => x.ConversationId == entity.ConversationId && x.UserId == entity.UserId)) return null;
        db.ConversationParticipants.Add(entity);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(ConversationParticipant entity)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        if (!await db.ConversationParticipants.Where(x => admin || false).AnyAsync(x => x.Id == entity.Id)) return false;
        db.ConversationParticipants.Update(entity);
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.ConversationId).IsModified = false;
        db.Entry(entity).Property(x => x.UserId).IsModified = false;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.ConversationParticipants.Where(x => admin || x.UserId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
