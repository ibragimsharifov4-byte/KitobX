using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ExchangeRequestRepository(KitobXDbContext db, CurrentUser user) : IExchangeRequestRepository
{
    public Task<List<ExchangeNoticeDto>> GetNoticesAsync()
    {
        var me = user.Id;
        var chats = db.ConversationParticipants.Where(p => p.UserId == me &&
            db.ConversationParticipants.Count(c => c.ConversationId == p.ConversationId) == 2);
        return db.ExchangeRequests.AsNoTracking()
            .Where(x => x.RequesterId == me || x.BookListing.UserId == me)
            .OrderByDescending(x => x.Id)
            .Select(x => new ExchangeNoticeDto
            {
                Id = x.Id,
                BookListingId = x.BookListingId,
                Title = x.BookListing.Book.Title,
                Person = x.RequesterId == me ? x.BookListing.User.FullName : x.Requester.FullName,
                Incoming = x.BookListing.UserId == me,
                Comment = x.Comment,
                Status = x.Status,
                CreatedAt = x.CreatedAt,
                ConversationId = x.Status != ExchangeStatus.Accepted ? null :
                    chats.Where(p => db.ConversationParticipants.Any(c => c.ConversationId == p.ConversationId &&
                        c.UserId == (x.RequesterId == me ? x.BookListing.UserId : x.RequesterId)))
                    .OrderBy(p => p.ConversationId).Select(p => (int?)p.ConversationId).FirstOrDefault()
            }).ToListAsync();
    }

    public Task<List<ExchangeRequest>> GetAllAsync(ExchangeRequestFilter filter)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        var query = db.ExchangeRequests.AsNoTracking().Where(x => admin || x.RequesterId == me || x.BookListing.UserId == me);
        if (filter.BookListingId != null) query = query.Where(x => x.BookListingId == filter.BookListingId);
        if (filter.RequesterId != null) query = query.Where(x => x.RequesterId == filter.RequesterId);
        if (!string.IsNullOrWhiteSpace(filter.Comment)) query = query.Where(x => EF.Functions.ILike(x.Comment, $"%{filter.Comment}%"));
        if (filter.Status != null) query = query.Where(x => x.Status == filter.Status);
        return query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<ExchangeRequest?> GetByIdAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return db.ExchangeRequests.AsNoTracking().Where(x => admin || x.RequesterId == me || x.BookListing.UserId == me).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<ExchangeRequest?> AddAsync(ExchangeRequest entity)
    {
        var me = user.Id;
        if (string.IsNullOrWhiteSpace(entity.Comment) || entity.Comment.Length > 500) return null;
        await using var transaction = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(17, {entity.BookListingId})");
        var available = await db.BookListings.AnyAsync(l => l.Id == entity.BookListingId &&
            l.UserId != me && l.Status == ListingStatus.Active &&
            (l.Type == ListingType.Exchange || l.Type == ListingType.SaleAndExchange));
        if (!available || await db.ExchangeRequests.AnyAsync(x => x.BookListingId == entity.BookListingId &&
            x.RequesterId == me && x.Status == ExchangeStatus.Pending)) return null;

        entity.RequesterId = me;
        entity.Status = ExchangeStatus.Pending;
        entity.Comment = entity.Comment.Trim();
        db.ExchangeRequests.Add(entity);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(ExchangeRequest entity)
    {
        var me = user.Id;
        var requests = db.ExchangeRequests.Where(x => x.Id == entity.Id && x.BookListing.UserId == me);
        if (entity.Status == ExchangeStatus.Completed && await db.Handovers.AnyAsync(h => h.ConfirmedAt != null && h.Kind == ListingType.Exchange && requests.Any(r => r.BookListingId == h.ListingId && r.RequesterId == h.ReaderId)))
            return await requests.Where(x => x.Status == ExchangeStatus.Accepted)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, ExchangeStatus.Completed)) == 1;
        if (entity.Status != ExchangeStatus.Accepted && entity.Status != ExchangeStatus.Rejected) return false;

        await using var transaction = await db.Database.BeginTransactionAsync();
        var changed = await requests.Where(x => x.Status == ExchangeStatus.Pending && x.RequesterId != me)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, entity.Status));
        if (changed == 0) return false;

        if (entity.Status == ExchangeStatus.Accepted)
        {
            var request = await requests.Select(x => new { x.RequesterId, x.BookListing.Book.Title }).SingleAsync();
            var other = request.RequesterId;
            var pair = string.CompareOrdinal(me, other) < 0 ? me + ":" + other : other + ":" + me;
            await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(18, hashtext({pair}))");
            var participants = db.ConversationParticipants;
            var exists = await participants.AnyAsync(p => p.UserId == me &&
                participants.Any(c => c.ConversationId == p.ConversationId && c.UserId == other) &&
                participants.Count(c => c.ConversationId == p.ConversationId) == 2);
            if (!exists)
            {
                var chat = new Conversation { Title = "Обмен · " + request.Title };
                participants.Add(new ConversationParticipant { Conversation = chat, UserId = me });
                participants.Add(new ConversationParticipant { Conversation = chat, UserId = other });
                await db.SaveChangesAsync();
            }
        }
        await transaction.CommitAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        var admin = user.IsAdmin;
        return await db.ExchangeRequests.Where(x => admin || x.RequesterId == me).Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}
