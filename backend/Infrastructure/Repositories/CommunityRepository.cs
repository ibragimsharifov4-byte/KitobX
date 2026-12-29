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

public class CommunityRepository(KitobXDbContext db, CurrentUser user, IOutputCacheStore cache) : ICommunityRepository
{
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(5));
    private Task<bool> IsAdmin(string id) =>
        db.UserRoles.AnyAsync(r => r.UserId == id && db.Roles.Any(role => role.Id == r.RoleId && role.Name == "Admin"));
    public async Task Visit(Guid visitor)
    {
        var day = Today;
        // Отдельные строки для браузера и аккаунта. Повторный визит не увеличивает счётчик.
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "SiteVisits" ("Day", "Visitor") VALUES ({day}, {visitor})
            ON CONFLICT DO NOTHING
            """);
        if (Guid.TryParse(user.Id, out var account))
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO "SiteVisits" ("Day", "Visitor", "UserId") VALUES ({day}, {account}, {user.Id})
                ON CONFLICT DO NOTHING
                """);
    }

    public async Task<ApiResponse<object>> Me()
    {
        var me = user.Id;
        var person = await db.Users.SingleAsync(x => x.Id == me);
        var profile = await db.UserProfiles.FirstOrDefaultAsync(x => x.UserId == me);
        var wishes = await db.Wishes.Where(x => x.UserId == me).ToListAsync();
        var favorites = await db.Favorites.Where(x => x.UserId == me).Select(x => new { x.Id, x.BookListingId }).ToListAsync();
        var matches = await (from ad in db.BookListings
            where ad.Status == ListingStatus.Active && ad.UserId != me &&
                (ad.Type == ListingType.Exchange || ad.Type == ListingType.SaleAndExchange) &&
                db.Wishes.Any(w => w.UserId == me && ad.Book.Title.ToLower().Contains(w.Title.ToLower()))
            from mine in db.BookListings
            where mine.Status == ListingStatus.Active && mine.UserId == me &&
                (mine.Type == ListingType.Exchange || mine.Type == ListingType.SaleAndExchange) &&
                db.Wishes.Any(w => w.UserId == ad.UserId && mine.Book.Title.ToLower().Contains(w.Title.ToLower()))
            select new { ad.Id, ad.Book.Title, Offered = mine.Book.Title }).Take(40).ToListAsync();
        return ApiResponse<object>.Ok(new {
            Name = person.FullName, profile?.City, profile?.Bio, profile?.AvatarUrl,
            Admin = user.IsAdmin, wishes, favorites, matches
        });
    }

    public async Task<ApiResponse<bool>> Edit(ProfileDto data)
    {
        var me = user.Id;
        var person = await db.Users.SingleAsync(x => x.Id == me);
        var profile = await db.UserProfiles.FirstOrDefaultAsync(x => x.UserId == me);
        if (profile == null)
        {
            profile = new UserProfile { UserId = me };
            db.UserProfiles.Add(profile);
        }
        person.FullName = data.Name.Trim();
        profile.City = data.City.Trim();
        profile.Bio = data.Bio.Trim();
        profile.AvatarUrl = data.AvatarUrl;
        await db.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true);
    }

    public async Task<ApiResponse<object>> Reader(string id)
    {
        var person = await db.Users.Where(x => x.Id == id).Select(x => x.FullName).FirstOrDefaultAsync();
        if (person == null) return ApiResponse<object>.NotFound();
        var profile = await db.UserProfiles.FirstOrDefaultAsync(x => x.UserId == id);
        var reviews = await db.Feedbacks.Where(x => x.RecipientId == id && x.Handover.ConfirmedAt != null)
            .OrderByDescending(x => x.Id).Select(x => new { x.Score, x.Comment, x.Handover.Title, x.CreatedAt }).ToListAsync();
        var deals = db.Handovers.Where(x => x.ConfirmedAt != null && (x.OwnerId == id || x.ReaderId == id));
        return ApiResponse<object>.Ok(new {
            Name = person, profile?.City, profile?.AvatarUrl, profile?.Bio, reviews,
            Exchanges = await deals.CountAsync(x => x.Kind == ListingType.Exchange),
            Gifts = await deals.CountAsync(x => x.Kind == ListingType.Free && x.OwnerId == id),
            Total = await deals.CountAsync()
        });
    }

    public async Task<ApiResponse<bool>> Wish(WishDto data)
    {
        var title = data.Title.Trim();
        var me = user.Id;
        if (!await db.Wishes.AnyAsync(x => x.UserId == me && x.Title.ToLower() == title.ToLower()))
        {
            db.Wishes.Add(new Wish { UserId = me, Title = title });
            await db.SaveChangesAsync();
        }
        return ApiResponse<bool>.Ok(true);
    }

    public async Task<ApiResponse<bool>> Remove(int id) =>
        ApiResponse<bool>.Ok(await db.Wishes.Where(x => x.Id == id && x.UserId == user.Id).ExecuteDeleteAsync() > 0);

    public async Task<ApiResponse<object>> Activity()
    {
        var me = user.Id;
        var now = DateTime.UtcNow;
        await db.Users.Where(x => x.Id == me && (x.LastSeen == null || x.LastSeen < now.AddSeconds(-25)))
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.LastSeen, now));
        var notices = await db.Notifications.Where(x => x.UserId == me).OrderByDescending(x => x.Id)
            .Take(50).Select(x => new { x.Id, x.Text, x.IsRead, x.CreatedAt }).ToListAsync();
        var chats = await db.Conversations.Where(c => db.ConversationParticipants.Any(p => p.UserId == me && p.ConversationId == c.Id))
            .Select(c => new {
                c.Id, c.Title,
                Peer = db.ConversationParticipants.Where(p => p.ConversationId == c.Id && p.UserId != me)
                    .OrderBy(p => p.Id).Select(p => new {
                        p.UserId, p.User.FullName,
                        AvatarUrl = db.UserProfiles.Where(x => x.UserId == p.UserId).Select(x => x.AvatarUrl).FirstOrDefault()
                    }).FirstOrDefault(),
                Last = db.Messages.Where(m => m.ConversationId == c.Id).OrderByDescending(m => m.Id)
                    .Select(m => new { m.Id, m.CreatedAt, m.Type, Text = m.Type == Domain.Enums.MessageType.Text ? m.Text.Substring(0, 120) : "", Mine = m.SenderId == me }).FirstOrDefault(),
                LastReadId = db.Messages.Where(m => m.ConversationId == c.Id && m.SenderId == me && m.IsRead).Max(m => (int?)m.Id),
                Online = db.ConversationParticipants.Any(p => p.ConversationId == c.Id && p.UserId != me && p.User.LastSeen > now.AddMinutes(-1)),
                Unread = db.Messages.Count(m => m.ConversationId == c.Id && m.SenderId != me && !m.IsRead)
            }).ToListAsync();
        return ApiResponse<object>.Ok(new { notices, chats = chats.OrderByDescending(c => c.Last?.Id).Select(c => new {
            c.Id, c.Title, c.Online, c.Unread, c.Last, c.LastReadId, Person = c.Peer?.FullName, PersonId = c.Peer?.UserId, AvatarUrl = c.Peer?.AvatarUrl
        }) });
    }

    public async Task<ApiResponse<bool>> Seen(int id)
    {
        await db.Notifications.Where(x => x.UserId == user.Id && x.Id <= id && !x.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsRead, true));
        return ApiResponse<bool>.Ok(true);
    }

    public async Task<ApiResponse<bool>> Read(int chat, int last)
    {
        var me = user.Id;
        if (!await db.ConversationParticipants.AnyAsync(p => p.ConversationId == chat && p.UserId == me))
            return ApiResponse<bool>.Fail(403, "Нет доступа");
        await db.Messages.Where(x => x.ConversationId == chat && x.Id <= last && x.SenderId != me && !x.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsRead, true));
        return ApiResponse<bool>.Ok(true);
    }

    public async Task<ApiResponse<object>> Dashboard(PaginationFilter? page, CancellationToken ct, string? search)
    {
        var today = Today;
        var start = today.AddDays(-29);
        var visits = db.SiteVisits.Where(v => v.Day >= start && v.Day <= today);
        var daily = await visits.GroupBy(v => v.Day).Select(g => new {
            Day = g.Key, Browsers = g.Count(x => x.UserId == null), Accounts = g.Count(x => x.UserId != null)
        }).OrderBy(x => x.Day).ToListAsync();
        var query = db.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(u => EF.Functions.ILike(u.FullName, "%" + search.Trim() + "%"));
        var userRows = query.OrderBy(u => u.FullName).ThenBy(u => u.Id).Select(u => new {
            u.Id, u.FullName, u.LastSeen, u.LockoutEnd, Locked = u.LockoutEnd > DateTimeOffset.UtcNow,
            City = db.UserProfiles.Where(p => p.UserId == u.Id).Select(p => p.City).FirstOrDefault(),
            AvatarUrl = db.UserProfiles.Where(p => p.UserId == u.Id).Select(p => p.AvatarUrl).FirstOrDefault(),
            Listings = db.BookListings.Count(l => l.UserId == u.Id),
            Admin = db.UserRoles.Any(r => r.UserId == u.Id && db.Roles.Any(role => role.Id == r.RoleId && role.Name == "Admin"))
        });
        var reportRows = db.Reports.AsNoTracking().OrderByDescending(r => r.Id).Select(r => new {
            r.Id, r.Comment, r.Status, r.BookListingId, r.BookListing.Book.Title, r.CreatedAt,
            Profile = db.Users.Where(u => u.Id == r.BookListing.UserId).Select(u => new {
                u.Id, u.FullName, u.LastSeen, u.LockoutEnd, Locked = u.LockoutEnd > DateTimeOffset.UtcNow,
                Admin = db.UserRoles.Any(a => a.UserId == u.Id && db.Roles.Any(role => role.Id == a.RoleId && role.Name == "Admin")),
                City = db.UserProfiles.Where(p => p.UserId == u.Id).Select(p => p.City).FirstOrDefault(),
                AvatarUrl = db.UserProfiles.Where(p => p.UserId == u.Id).Select(p => p.AvatarUrl).FirstOrDefault(),
                Listings = db.BookListings.Count(l => l.UserId == u.Id)
            }).FirstOrDefault(),
            Reporter = r.Reporter.FullName, Owner = r.BookListing.User.FullName, r.BookListing.UserId
        });
        var userPage = page == null ? null : await userRows.PageAsync(page, ct);
        var reportPage = page == null ? null : await reportRows.PageAsync(page, ct);
        var users = userPage?.Items ?? await userRows.ToListAsync(ct);
        var reports = reportPage?.Items ?? await reportRows.ToListAsync(ct);
        var confirmed = db.Handovers.Where(x => x.ConfirmedAt != null);
        return ApiResponse<object>.Ok(new {
            users, reports, daily, today,
            FilteredCount = userPage?.TotalRecords, UsersCount = await db.Users.CountAsync(ct), UserPages = userPage?.TotalPages, ReportPages = reportPage?.TotalPages,
            Audit = await db.Database.SqlQueryRaw<AuditRow>("""
                SELECT actor AS "Actor",action AS "Action",target AS "Target",created AS "Created"
                FROM market_audit ORDER BY id DESC LIMIT 30
                """).ToListAsync(ct),
            EventCount = await db.Database.SqlQueryRaw<long>("""SELECT count(*) AS "Value" FROM marketplace_events WHERE handled IS NOT NULL""").SingleAsync(ct),
            Holds = await db.Reservations.CountAsync(x => x.ClosedAt == null && x.ExpiresAt > DateTime.UtcNow, ct),
            PendingReports = await db.Reports.CountAsync(r => (int)r.Status == 0, ct),
            FirstDay = await db.SiteVisits.MinAsync(v => (DateOnly?)v.Day),
            Browsers = await visits.Where(v => v.UserId == null).Select(v => v.Visitor).Distinct().CountAsync(),
            Accounts = await visits.Where(v => v.UserId != null).Select(v => v.UserId).Distinct().CountAsync(),
            Listings = await db.BookListings.CountAsync(),
            Active = await db.BookListings.CountAsync(x => x.Status == ListingStatus.Active),
            Confirmed = await confirmed.CountAsync(),
            Exchanges = await confirmed.CountAsync(x => x.Kind == ListingType.Exchange)
        });
    }

    public record AuditRow(string Actor, string Action, string Target, DateTime Created);

    private Task<int> Audit(string action, string target) => db.Database.ExecuteSqlInterpolatedAsync(
        $"INSERT INTO market_audit(actor,action,target) VALUES ({user.Id},{action},{target})");

    public async Task<ApiResponse<bool>> Warn(string id, WarningDto data)
    {
        if (id == user.Id || await IsAdmin(id)) return ApiResponse<bool>.Fail(403, "Нельзя предупредить администратора");
        if (!await db.Users.AnyAsync(x => x.Id == id)) return ApiResponse<bool>.NotFound();
        if (string.IsNullOrWhiteSpace(data.Text) || data.Text.Length > 500)
            return ApiResponse<bool>.Fail(400, "Введи текст до 500 символов");
        db.Notifications.Add(new Notification {
            UserId = id, Type = NotificationType.System, Text = "Предупреждение от администрации KitobX · " + data.Text.Trim()
        });
        await db.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true);
    }

    public async Task<ApiResponse<bool>> Lock(string id, bool locked)
    {
        if (id == user.Id || await IsAdmin(id))
            return ApiResponse<bool>.Fail(403, "Нельзя изменить доступ администратора");
        var person = await db.Users.SingleOrDefaultAsync(x => x.Id == id);
        if (person == null) return ApiResponse<bool>.NotFound();
        await using var tx = await db.Database.BeginTransactionAsync();
        await Audit(locked ? "Блокировка" : "Разблокировка", id);
        person.LockoutEnd = locked ? DateTimeOffset.UtcNow.AddYears(1) : null;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return ApiResponse<bool>.Ok(true);
    }

    public async Task<ApiResponse<bool>> Resolve(int id)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var report = await db.Reports.SingleOrDefaultAsync(x => x.Id == id);
        if (report == null) return ApiResponse<bool>.NotFound();
        if (report.Status == ModerationStatus.Reviewed) return ApiResponse<bool>.Ok(true);
        report.Status = ModerationStatus.Reviewed;
        db.Notifications.Add(new Notification { UserId = report.ReporterId, Text = $"Жалоба рассмотрена · №{id}" });
        await Audit("Рассмотрение жалобы", id.ToString());
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return ApiResponse<bool>.Ok(true);
    }

    public async Task<ApiResponse<bool>> Close(int id)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(21,{id})");
        if (await db.Handovers.AnyAsync(x => x.ListingId == id)) return ApiResponse<bool>.Fail(409, "Есть запись о передаче");
        var count = await db.BookListings.Where(x => x.Id == id && x.Status <= ListingStatus.Reserved)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, ListingStatus.Closed));
        if (count == 0) return ApiResponse<bool>.Fail(409, "Книга недоступна");
        await db.Reservations.Where(r => r.ListingId == id && r.ClosedAt == null)
            .ExecuteUpdateAsync(u => u.SetProperty(r => r.ClosedAt, DateTime.UtcNow).SetProperty(r => r.Reason, "cancelled"));
        await Audit("Снятие объявления", id.ToString());
        await tx.CommitAsync();
        await cache.EvictByTagAsync("BookListing", default);
        return ApiResponse<bool>.Ok(true);
    }
}
