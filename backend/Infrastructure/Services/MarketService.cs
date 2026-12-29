using Application.DTOs;
using Application.Responses;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class MarketService(KitobXDbContext db, CurrentUser user)
{
    public async Task<ApiResponse<bool>> Restore(int id, CancellationToken ct)
    {
        if (!user.IsAdmin) return ApiResponse<bool>.Fail(403, "Нет доступа");
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(21,{id})", ct);
        var count = await db.BookListings.Where(x => x.Id == id && x.Status == ListingStatus.Closed &&
            !db.Handovers.Any(h => h.ListingId == id)).ExecuteUpdateAsync(u => u.SetProperty(x => x.Status, ListingStatus.Active), ct);
        if (count == 0) return ApiResponse<bool>.Fail(409, "Книга недоступна");
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO market_audit(actor,action,target) VALUES ({user.Id},'Восстановление объявления',{id.ToString()})", ct);
        await tx.CommitAsync(ct);
        return ApiResponse<bool>.Ok(true);
    }

    public async Task<object> Overview(CancellationToken ct)
    {
        var me = user.Id;
        var now = DateTime.UtcNow;
        var holds = await (from r in db.Reservations
            join ad in db.BookListings on r.ListingId equals ad.Id
            where r.BuyerId == me || ad.UserId == me
            orderby r.ClosedAt == null descending, r.Id descending
            select new { r.Id, r.ListingId, ad.Book.Title, seller = ad.UserId == me, r.ExpiresAt,
                status = r.Reason ?? (r.ExpiresAt <= now ? "expired" : r.ApprovedAt == null ? "pending" : "approved") })
            .Take(100).ToListAsync(ct);
        var offers = await (from o in db.PriceOffers
            join ad in db.BookListings on o.ListingId equals ad.Id
            where o.BuyerId == me || ad.UserId == me
            orderby o.Id descending
            select new { o.Id, o.ListingId, ad.Book.Title, o.Amount, o.ExpiresAt, partnerId = o.BuyerId == me ? ad.UserId : o.BuyerId, mine = o.SenderId == me,
                status = o.Status == "Pending" && o.ExpiresAt <= now ? "Expired" : o.Status }).Take(100).ToListAsync(ct);
        var watches = await db.SavedSearches.Where(x => x.UserId == me).OrderByDescending(x => x.Id)
            .Select(x => new { x.Id, x.Term, x.City, x.MaxPrice, x.SellerId, x.Paused,
                seller = db.Users.Where(u => u.Id == x.SellerId).Select(u => u.FullName).FirstOrDefault() }).ToListAsync(ct);
        return new { holds, offers, watches };
    }

    public async Task<ApiResponse<bool>> Watch(int id, WatchInput input, CancellationToken ct)
    {
        var me = user.Id;
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(38,hashtext({me}))", ct);
        var rows = db.SavedSearches.Where(x => x.UserId == me);
        var item = await rows.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (id != 0 && item == null) return ApiResponse<bool>.NotFound();
        if (input.SellerId != null && (input.SellerId == me || !await db.Users.AnyAsync(x => x.Id == input.SellerId, ct)))
            return ApiResponse<bool>.Fail(400, "Нет доступа");
        var term = input.Term.Trim();
        var city = input.City.Trim();
        if (input.SellerId == null && term == "" && city == "" && input.MaxPrice == null)
            return ApiResponse<bool>.Fail(400, "Укажи условия поиска");
        if (await rows.AnyAsync(x => x.Id != id && x.SellerId == input.SellerId &&
            (input.SellerId != null || x.Term == term && x.City == city && x.MaxPrice == input.MaxPrice), ct))
            return ApiResponse<bool>.Fail(409, "Подписка уже есть");
        if (item == null && input.SellerId != null)
            db.Notifications.Add(new Notification { UserId = input.SellerId, Text = "Новый подписчик" });
        if (item == null) db.SavedSearches.Add(item = new SavedSearch { UserId = me });
        item.Term = term;
        item.City = city;
        item.SellerId = input.SellerId;
        item.MaxPrice = input.MaxPrice;
        item.Paused = input.Paused;
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return ApiResponse<bool>.Ok(true);
    }

    public Task<int> Remove(int id, CancellationToken ct) =>
        db.SavedSearches.Where(x => x.UserId == user.Id && x.Id == id).ExecuteDeleteAsync(ct);

    public Task<int> Clear(CancellationToken ct) =>
        db.BookViews.Where(x => x.UserId == user.Id).ExecuteDeleteAsync(ct);

    public async Task<object> Info(int id, CancellationToken ct)
    {
        var ad = await db.BookListings.Where(x => x.Id == id && (x.Status <= ListingStatus.Reserved || x.UserId == user.Id))
            .Select(x => new { x.UserId }).SingleOrDefaultAsync(ct);
        if (ad == null) return new { };
        return new {
            followers = await db.SavedSearches.CountAsync(x => x.SellerId == ad.UserId, ct),
            watchId = await db.SavedSearches.Where(x => x.SellerId == ad.UserId && x.UserId == user.Id).Select(x => x.Id).FirstOrDefaultAsync(ct),
            prices = await db.PriceChanges.Where(x => x.ListingId == id).OrderByDescending(x => x.Id).Take(50)
                .Select(x => new { x.OldPrice, x.NewPrice, x.ChangedAt }).ToListAsync(ct)
        };
    }

    public async Task<ApiResponse<bool>> Offer(OfferInput data, string action, CancellationToken ct)
    {
        var me = user.Id;
        var id = data.ListingId;
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(21,{id})", ct);
        var ad = await db.BookListings.SingleOrDefaultAsync(x => x.Id == id, ct);
        if (ad == null || ad.Status != ListingStatus.Active || ad.Type is not (ListingType.Sale or ListingType.SaleAndExchange))
            return ApiResponse<bool>.Fail(409, "Книга недоступна");
        var now = DateTime.UtcNow;
        var active = db.PriceOffers.Where(x => x.ListingId == id && x.Status == "Pending" && x.ExpiresAt > now);
        var buyer = me;
        if (data.PreviousId != null)
        {
            var prior = await active.SingleOrDefaultAsync(x => x.Id == data.PreviousId, ct);
            if (prior == null) return ApiResponse<bool>.Fail(409, "Заявка недоступна");
            if (prior.SenderId == me || me != prior.BuyerId && me != ad.UserId) return ApiResponse<bool>.Fail(403, "Нет доступа");
            buyer = prior.BuyerId;
            prior.Status = action switch { "accept" => "Accepted", "reject" => "Rejected", _ => "Countered" };
        }
        else if (action != "send" || me == ad.UserId || await active.AnyAsync(x => x.BuyerId == me, ct))
            return ApiResponse<bool>.Fail(409, "Заявка недоступна");
        if (action == "send")
            db.PriceOffers.Add(new PriceOffer { ListingId = id, BuyerId = buyer, SenderId = me, Amount = data.Amount });
        var label = action switch { "accept" => "Цена согласована", "reject" => "Цена отклонена", _ => $"Предложение · {data.Amount} TJS" };
        db.Notifications.Add(new Notification { UserId = me == buyer ? ad.UserId : buyer, Text = $"{label} · №{id}" });
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return ApiResponse<bool>.Ok(true);
    }
}
