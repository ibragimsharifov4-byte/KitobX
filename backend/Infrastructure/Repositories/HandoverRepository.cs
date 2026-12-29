using Application.Responses;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Services;
using Application.DTOs;
using Application.Interfaces.Repositories;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class HandoverRepository(KitobXDbContext db, CurrentUser user, IOutputCacheStore cache) : IHandoverRepository
{
    private IQueryable<Handover> Mine => db.Handovers.Where(x => x.OwnerId == user.Id || x.ReaderId == user.Id);

    public async Task<ApiResponse<object>> History(PaginationFilter? page, CancellationToken ct, int? conversationId)
    {
        var me = user.Id;
        var query = Mine.AsNoTracking().Where(x => conversationId == null || x.ConversationId == conversationId).OrderByDescending(x => x.Id).Select(x => new {
            x.Id, x.ListingId, x.Title, x.ConversationId, x.Kind, x.CreatedAt, x.ConfirmedAt,
            Owner = x.OwnerId == me,
            Partner = db.Users.Where(u => u.Id == (x.OwnerId == me ? x.ReaderId : x.OwnerId)).Select(u => u.FullName).FirstOrDefault(),
            Rated = db.Feedbacks.Any(f => f.HandoverId == x.Id && f.AuthorId == me)
        });
        return ApiResponse<object>.Ok(page == null ? await query.ToListAsync(ct) : await query.PageAsync(page, ct));
    }

    public async Task<ApiResponse<int>> Start(StartDto data)
    {
        var me = user.Id;
        var ids = await db.ConversationParticipants.Where(x => x.ConversationId == data.ConversationId)
            .Select(x => x.UserId).ToListAsync();
        if (ids.Count != 2 || !ids.Contains(me) || ids.Distinct().Count() != 2)
            return ApiResponse<int>.Fail(403, "Нужен личный чат");
        var other = ids.First(x => x != me);
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(21, {data.ListingId})");
        var hold = await db.Reservations.SingleOrDefaultAsync(x => x.ListingId == data.ListingId && x.ClosedAt == null && x.ExpiresAt > DateTime.UtcNow);
        if (hold != null)
        {
            if (hold.BuyerId != other) return ApiResponse<int>.Fail(409, "Книга забронирована");
            hold.ClosedAt = DateTime.UtcNow;
            hold.Reason = "handover";
        }
        var ad = await db.BookListings.Include(x => x.Book).FirstOrDefaultAsync(x => x.Id == data.ListingId && x.UserId == me);
        if (ad == null || ad.Status > ListingStatus.Reserved || await db.Handovers.AnyAsync(x => x.ListingId == data.ListingId))
            return ApiResponse<int>.Fail(409, "Объявление недоступно или уже ожидает подтверждения");
        if (ad.Type == ListingType.SaleAndExchange ? data.Kind != ListingType.Sale && data.Kind != ListingType.Exchange : data.Kind != ad.Type)
            return ApiResponse<int>.Fail(400, "Выбери подходящий вид передачи");
        var item = new Handover {
            ListingId = ad.Id, ConversationId = data.ConversationId, Kind = data.Kind, OwnerId = me,
            ReaderId = other, Title = ad.Book.Title, PreviousStatus = ad.Status
        };
        db.Handovers.Add(item);
        ad.Status = ListingStatus.Reserved;
        db.Notifications.Add(new Notification { UserId = other, Text = $"Подтверди получение «{item.Title}» в чате, если книга уже у тебя." });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        await cache.EvictByTagAsync("BookListing", default);
        return ApiResponse<int>.Ok(item.Id);
    }

    public async Task<ApiResponse<bool>> Reply(int id, bool confirm, int? offeredId)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var listing = await Mine.Where(x => x.Id == id).Select(x => x.ListingId).FirstOrDefaultAsync();
        foreach (var key in new[] { listing, offeredId ?? listing }.Distinct().Order())
            await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(21, {key})");
        var item = await Mine.FirstOrDefaultAsync(x => x.Id == id && x.ConfirmedAt == null);
        if (item == null || (confirm && item.ReaderId != user.Id))
            return ApiResponse<bool>.Fail(409, "Подтверждение недоступно");
        var ad = await db.BookListings.FirstOrDefaultAsync(x => x.Id == listing && x.UserId == item.OwnerId);
        if (confirm)
        {
            if (ad == null || ad.Status != ListingStatus.Reserved) return ApiResponse<bool>.Fail(409, "Объявление недоступно");
            if (offeredId is int second)
            {
                if (item.Kind != ListingType.Exchange || second == listing)
                    return ApiResponse<bool>.Fail(400, "Нужна другая книга для обмена");
                var offered = await db.BookListings.Include(x => x.Book).SingleOrDefaultAsync(x => x.Id == second &&
                    x.UserId == item.ReaderId && x.Status == ListingStatus.Active &&
                    (x.Type == ListingType.Exchange || x.Type == ListingType.SaleAndExchange));
                var consent = await db.Reservations.SingleOrDefaultAsync(x => x.ListingId == second &&
                    x.BuyerId == item.OwnerId && x.ClosedAt == null && x.ExpiresAt > DateTime.UtcNow);
                if (offered == null || consent == null || await db.Handovers.AnyAsync(x => x.ListingId == second))
                    return ApiResponse<bool>.Fail(409, "Собеседник должен забронировать вторую книгу");
                consent.Reason = "handover";
                consent.ClosedAt = DateTime.UtcNow;
                offered.Status = ListingStatus.Exchanged;
                item.Title += " ↔ " + offered.Book.Title;
                await db.PurchaseRequests.Where(x => x.BookListingId == second &&
                    (x.Status == PurchaseStatus.Pending || x.Status == PurchaseStatus.Accepted))
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, PurchaseStatus.Rejected));
                await db.ExchangeRequests.Where(x => x.BookListingId == second &&
                    (x.Status == ExchangeStatus.Pending || x.Status == ExchangeStatus.Accepted))
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, x => x.RequesterId == item.OwnerId
                        ? ExchangeStatus.Completed : ExchangeStatus.Rejected));
            }
            await db.Reservations.Where(r => r.ListingId == listing && r.BuyerId == item.ReaderId && r.Reason == "handover")
                .ExecuteUpdateAsync(u => u.SetProperty(r => r.Reason, "completed"));
            await db.PriceOffers.Where(o => o.ListingId == listing && o.Status == "Pending")
                .ExecuteUpdateAsync(u => u.SetProperty(o => o.Status, "Closed"));
            item.ConfirmedAt = DateTime.UtcNow;
            ad.Status = item.Kind == ListingType.Exchange ? ListingStatus.Exchanged :
                item.Kind == ListingType.Free ? ListingStatus.Gifted : ListingStatus.Sold;
            await db.PurchaseRequests.Where(x => x.BookListingId == listing &&
                (x.Status == PurchaseStatus.Pending || x.Status == PurchaseStatus.Accepted))
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, x => x.BuyerId == item.ReaderId && item.Kind == ListingType.Sale
                    ? PurchaseStatus.Accepted : PurchaseStatus.Rejected));
            if (item.Kind == ListingType.Exchange)
                await db.ExchangeRequests.Where(x => x.BookListingId == listing && x.RequesterId == item.ReaderId && x.Status == ExchangeStatus.Accepted)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, ExchangeStatus.Completed));
            await db.ExchangeRequests.Where(x => x.BookListingId == listing && x.Status == ExchangeStatus.Pending)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, ExchangeStatus.Rejected));
        }
        else
        {
            if (ad?.Status == ListingStatus.Reserved) ad.Status = item.PreviousStatus;
            await db.Reservations.Where(r => r.ListingId == listing && r.Reason == "handover")
                .ExecuteUpdateAsync(u => u.SetProperty(r => r.Reason, "cancelled"));
            db.Handovers.Remove(item);
        }
        db.Notifications.Add(new Notification {
            UserId = user.Id == item.OwnerId ? item.ReaderId : item.OwnerId,
            Text = confirm ? $"Получение «{item.Title}» подтверждено. Можно оставить отзыв." : $"Передача «{item.Title}» отменена."
        });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        await cache.EvictByTagAsync("BookListing", default);
        return ApiResponse<bool>.Ok(true);
    }

    public async Task<ApiResponse<bool>> Review(int id, RatingDto data)
    {
        var me = user.Id;
        var item = await Mine.SingleOrDefaultAsync(x => x.Id == id && x.ConfirmedAt != null);
        if (item == null)
            return ApiResponse<bool>.Fail(400, "Нужна подтверждённая передача и оценка от 1 до 5");
        var recipient = item.OwnerId == me ? item.ReaderId : item.OwnerId;
        db.Feedbacks.Add(new Feedback { HandoverId = id, AuthorId = me, RecipientId = recipient, Score = data.Score, Comment = data.Comment.Trim() });
        db.Notifications.Add(new Notification { UserId = recipient, Text = $"Новая оценка за «{item.Title}» · {data.Score}/5" });
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException e) when (e.InnerException is Npgsql.PostgresException { SqlState: "23505" })
        { return ApiResponse<bool>.Fail(409, "Отзыв уже сохранён"); }
        return ApiResponse<bool>.Ok(true);
    }
}
