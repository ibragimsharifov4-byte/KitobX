using Application.Responses;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class ReservationService(KitobXDbContext db, CurrentUser user)
{
    public async Task<ApiResponse<object>> State(int id, string action, CancellationToken ct)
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
        if (action == "reserve")
        {
            if (ad.UserId == user.Id) return ApiResponse<object>.Fail(403, "Это твоё объявление");
            if (ad.Status != ListingStatus.Active || item != null && item.BuyerId != user.Id)
                return ApiResponse<object>.Fail(409, "Книга недоступна");
            if (item == null)
            {
                item = new Reservation { ListingId = id, BuyerId = user.Id, CreatedAt = now, ExpiresAt = now.AddMinutes(30) };
                db.Reservations.Add(item);
            }
        }
        if (action == "cancel" && item != null)
        {
            if (item.BuyerId != user.Id) return ApiResponse<object>.Fail(403, "Нет доступа");
            item.ClosedAt = now;
            item.Reason = "cancelled";
            item = null;
        }
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return ApiResponse<object>.Ok(new { mine = item?.BuyerId == user.Id, expiresAt = item?.ExpiresAt });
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
        await db.Reservations.Where(x => x.ClosedAt == null && x.ExpiresAt <= now)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.ClosedAt, now).SetProperty(x => x.Reason, "expired"), context.CancellationToken);
    }
}
