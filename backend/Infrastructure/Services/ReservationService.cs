using Application.Responses;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class ReservationService(KitobXDbContext db, CurrentUser user)
{
    public async Task<ApiResponse<object>> State(int id, string action, CancellationToken ct, int? requestId = null)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(21, {id})", ct);
        var ad = await db.BookListings.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new { x.Status, x.UserId }).SingleOrDefaultAsync(ct);
        if (ad == null) return ApiResponse<object>.NotFound();
        var now = DateTime.UtcNow;
        var open = db.Reservations.Where(x => x.ListingId == id && x.ClosedAt == null);
        var item = await open.SingleOrDefaultAsync(ct);
        if (item != null && Reservation.Available(item.ExpiresAt, now))
        {
            if (action == "reserve")
                await open.ExecuteUpdateAsync(s => s.SetProperty(x => x.ClosedAt, now).SetProperty(x => x.Reason, "expired"), ct);
            item = null;
        }
        if (action is "approve" or "reject")
        {
            if (ad.UserId != user.Id) return ApiResponse<object>.Fail(403, "Нет доступа");
            if (item == null || item.Id != requestId || item.ApprovedAt != null || ad.Status != ListingStatus.Active)
                return ApiResponse<object>.Fail(409, "Заявка недоступна");
            db.Notifications.Add(new Notification { UserId = item.BuyerId, Text = (action == "approve" ? "Бронь подтверждена на 24 часа" : "Бронь отклонена") + $" · №{id}" });
            if (action == "approve")
            {
                item.ApprovedAt = now;
                item.ExpiresAt = now.AddDays(1);
            }
            else
            {
                item.ClosedAt = now;
                item.Reason = "rejected";
                item = null;
            }
        }
        if (action == "reserve")
        {
            if (ad.UserId == user.Id) return ApiResponse<object>.Fail(403, "Это твоё объявление");
            if (ad.Status != ListingStatus.Active || item != null && item.BuyerId != user.Id)
                return ApiResponse<object>.Fail(409, "Книга недоступна");
            if (item == null)
            {
                item = new Reservation { ListingId = id, BuyerId = user.Id, CreatedAt = now, ExpiresAt = now.AddMinutes(30) };
                db.Reservations.Add(item);
                db.Notifications.Add(new Notification { UserId = ad.UserId, Text = $"Новая заявка на бронь · №{id}" });
            }
        }
        if (action == "cancel" && item != null)
        {
            if (item.BuyerId != user.Id) return ApiResponse<object>.Fail(403, "Нет доступа");
            item.ClosedAt = now;
            item.Reason = "cancelled";
            db.Notifications.Add(new Notification { UserId = ad.UserId, Text = $"Бронь отменена · №{id}" });
            item = null;
        }
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return ApiResponse<object>.Ok(new { approved = item?.ApprovedAt != null, mine = item?.BuyerId == user.Id, expiresAt = item?.ExpiresAt });
    }
}

public class ExpireReservations(KitobXDbContext db) : Quartz.IJob
{
    public async Task Execute(Quartz.IJobExecutionContext context)
    {
        var now = DateTime.UtcNow;
        await db.Promotions.Where(x => x.Status == PromotionStatus.Active &&
            x.CreatedAt.AddDays(x.PromotionPlan.DurationDays) <= now)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, PromotionStatus.Expired), context.CancellationToken);
        await db.Database.ExecuteSqlRawAsync("""
            WITH expired AS (UPDATE "Reservations" SET "ClosedAt"=now(), "Reason"='expired'
              WHERE "ClosedAt" IS NULL AND "ExpiresAt"<=now() RETURNING "BuyerId","ListingId")
            INSERT INTO "Notifications" ("UserId","Text","CreatedAt","Type","IsRead")
            SELECT "BuyerId",'Бронь истекла · №'||"ListingId",now(),0,false FROM expired
            """, context.CancellationToken);
    }
}
