using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Quartz;

namespace Infrastructure.Jobs;

[DisallowConcurrentExecution]
public class ReminderJob(KitobXDbContext db) : IJob
{
    public async Task Execute(IJobExecutionContext context) => await Send(DateTime.UtcNow, context.CancellationToken);

    public async Task Send(DateTime now, CancellationToken ct)
    {
        var start = now.AddHours(5).Date.AddHours(-5);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(25, -1)", ct);
        var blocked = await db.NotificationPreferences.Where(x => !x.PushEnabled).Select(x => x.UserId).ToListAsync(ct);
        var excluded = blocked.ToHashSet();
        var sent = await db.Notifications.Where(x => x.CreatedAt >= start && x.Text.StartsWith("Напоминание · "))
            .Select(x => new { x.UserId, x.Text }).ToListAsync(ct);
        var known = sent.Select(x => (x.UserId, x.Text)).ToHashSet();
        void Add(string id, string text)
        {
            text = "Напоминание · " + text;
            if (!excluded.Contains(id) && known.Add((id, text)))
                db.Notifications.Add(new Notification { UserId = id, Text = text, CreatedAt = now });
        }
        var pending = db.Handovers.AsNoTracking().Where(x => x.ConfirmedAt == null && x.CreatedAt < start);
        foreach (var id in await pending.Select(x => x.ReaderId).Distinct().ToListAsync(ct))
            Add(id, "Подтверди получение, если книга уже у тебя.");
        foreach (var id in await pending.Select(x => x.OwnerId).Distinct().ToListAsync(ct))
            Add(id, "Проверь незавершённые передачи.");
        var exchange = db.ExchangeRequests.Where(x => x.CreatedAt < start && x.Status == ExchangeStatus.Pending &&
            x.BookListing.Status == ListingStatus.Active).Select(x => x.BookListing.UserId);
        var purchase = db.PurchaseRequests.Where(x => x.CreatedAt < start && x.Status == PurchaseStatus.Pending &&
            x.BookListing.Status == ListingStatus.Active).Select(x => x.BookListing.UserId);
        foreach (var id in await exchange.Union(purchase).ToListAsync(ct))
            Add(id, "Есть заявки, ожидающие ответа.");
        var ending = db.Promotions.Where(x => x.Status == PromotionStatus.Active &&
            x.CreatedAt.AddDays(x.PromotionPlan.DurationDays) > now &&
            x.CreatedAt.AddDays(x.PromotionPlan.DurationDays) <= now.AddDays(1));
        foreach (var id in await ending.Select(x => x.BookListing.UserId).Distinct().ToListAsync(ct))
            Add(id, "Срок продвижения объявления заканчивается в ближайшие сутки.");
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }
}
