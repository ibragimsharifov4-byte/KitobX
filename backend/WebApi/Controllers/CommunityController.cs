using Application.Responses;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CommunityController(KitobXDbContext db, CurrentUser user, IOutputCacheStore cache) : ControllerBase
{
    public record ProfileDto(string Name, string City, string Bio, string AvatarUrl);
    public record WishDto(string Title);

    [HttpGet("me")]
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

    [HttpPut("me")]
    public async Task<ApiResponse<bool>> Edit(ProfileDto data)
    {
        if (string.IsNullOrWhiteSpace(data.Name) || data.Name.Length > 70 || data.Bio.Length > 500 || data.City.Length > 80 ||
            (data.AvatarUrl != "" && !data.AvatarUrl.StartsWith("/uploads/")))
            return ApiResponse<bool>.Fail(400, "Проверь поля профиля");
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

    [AllowAnonymous]
    [HttpGet("reader/{id}")]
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

    [HttpPost("wishes")]
    public async Task<ApiResponse<bool>> Wish(WishDto data)
    {
        var title = data.Title.Trim();
        if (title.Length < 2 || title.Length > 150) return ApiResponse<bool>.Fail(400, "Введи название книги");
        var me = user.Id;
        if (!await db.Wishes.AnyAsync(x => x.UserId == me && x.Title.ToLower() == title.ToLower()))
        {
            db.Wishes.Add(new Wish { UserId = me, Title = title });
            await db.SaveChangesAsync();
        }
        return ApiResponse<bool>.Ok(true);
    }

    [HttpDelete("wishes/{id:int}")]
    public async Task<ApiResponse<bool>> Remove(int id) =>
        ApiResponse<bool>.Ok(await db.Wishes.Where(x => x.Id == id && x.UserId == user.Id).ExecuteDeleteAsync() > 0);

    [HttpGet("activity")]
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
                Online = db.ConversationParticipants.Any(p => p.ConversationId == c.Id && p.UserId != me && p.User.LastSeen > now.AddMinutes(-1)),
                Unread = db.Messages.Count(m => m.ConversationId == c.Id && m.SenderId != me && !m.IsRead)
            }).ToListAsync();
        return ApiResponse<object>.Ok(new { notices, chats = chats.OrderByDescending(c => c.Last?.Id).Select(c => new {
            c.Id, c.Title, c.Online, c.Unread, c.Last, Person = c.Peer?.FullName, PersonId = c.Peer?.UserId, AvatarUrl = c.Peer?.AvatarUrl
        }) });
    }

    [HttpPost("seen/{id:int}")]
    public async Task<ApiResponse<bool>> Seen(int id)
    {
        await db.Notifications.Where(x => x.UserId == user.Id && x.Id <= id && !x.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsRead, true));
        return ApiResponse<bool>.Ok(true);
    }

    [HttpPost("read/{chat:int}/{last:int}")]
    public async Task<ApiResponse<bool>> Read(int chat, int last)
    {
        var me = user.Id;
        if (!await db.ConversationParticipants.AnyAsync(p => p.ConversationId == chat && p.UserId == me))
            return ApiResponse<bool>.Fail(403, "Нет доступа");
        await db.Messages.Where(x => x.ConversationId == chat && x.Id <= last && x.SenderId != me && !x.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsRead, true));
        return ApiResponse<bool>.Ok(true);
    }

    // Дни отчёта считаем по времени Душанбе.
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow.AddHours(5));

    [AllowAnonymous]
    [HttpPost("visit")]
    public async Task<IActionResult> Visit()
    {
        if (!Guid.TryParseExact(Request.Cookies["kitobx-visitor"], "N", out var visitor) || visitor == Guid.Empty)
        {
            visitor = Guid.NewGuid();
            Response.Cookies.Append("kitobx-visitor", visitor.ToString("N"), new CookieOptions {
                HttpOnly = true, SameSite = SameSiteMode.Lax, Secure = Request.IsHttps,
                MaxAge = TimeSpan.FromDays(30), Path = "/api/community"
            });
        }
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
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public async Task<ApiResponse<object>> Dashboard()
    {
        var today = Today;
        var start = today.AddDays(-29);
        var visits = db.SiteVisits.Where(v => v.Day >= start && v.Day <= today);
        var daily = await visits.GroupBy(v => v.Day).Select(g => new {
            Day = g.Key, Browsers = g.Count(x => x.UserId == null), Accounts = g.Count(x => x.UserId != null)
        }).OrderBy(x => x.Day).ToListAsync();
        var users = await db.Users.OrderBy(u => u.FullName).Select(u => new {
            u.Id, u.FullName, u.LastSeen, u.LockoutEnd, Locked = u.LockoutEnd > DateTimeOffset.UtcNow,
            City = db.UserProfiles.Where(p => p.UserId == u.Id).Select(p => p.City).FirstOrDefault(),
            AvatarUrl = db.UserProfiles.Where(p => p.UserId == u.Id).Select(p => p.AvatarUrl).FirstOrDefault(),
            Listings = db.BookListings.Count(l => l.UserId == u.Id),
            Admin = db.UserRoles.Any(r => r.UserId == u.Id && db.Roles.Any(role => role.Id == r.RoleId && role.Name == "Admin"))
        }).ToListAsync();
        var reports = await db.Reports.OrderByDescending(r => r.Id).Select(r => new {
            r.Id, r.Comment, r.Status, r.BookListingId, r.BookListing.Book.Title, r.CreatedAt,
            Reporter = r.Reporter.FullName, Owner = r.BookListing.User.FullName, r.BookListing.UserId
        }).ToListAsync();
        var confirmed = db.Handovers.Where(x => x.ConfirmedAt != null);
        return ApiResponse<object>.Ok(new {
            users, reports, daily, today,
            FirstDay = await db.SiteVisits.MinAsync(v => (DateOnly?)v.Day),
            Browsers = await visits.Where(v => v.UserId == null).Select(v => v.Visitor).Distinct().CountAsync(),
            Accounts = await visits.Where(v => v.UserId != null).Select(v => v.UserId).Distinct().CountAsync(),
            Listings = await db.BookListings.CountAsync(),
            Active = await db.BookListings.CountAsync(x => x.Status == ListingStatus.Active),
            Confirmed = await confirmed.CountAsync(),
            Exchanges = await confirmed.CountAsync(x => x.Kind == ListingType.Exchange)
        });
    }

    private Task<bool> IsAdmin(string id) =>
        db.UserRoles.AnyAsync(r => r.UserId == id && db.Roles.Any(role => role.Id == r.RoleId && role.Name == "Admin"));

    public record WarningDto(string Text);

    [Authorize(Roles = "Admin")]
    [HttpPost("admin/users/{id}/warn")]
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

    [Authorize(Roles = "Admin")]
    [HttpPost("admin/users/{id}/{locked:bool}")]
    public async Task<ApiResponse<bool>> Lock(string id, bool locked)
    {
        if (id == user.Id || await IsAdmin(id))
            return ApiResponse<bool>.Fail(403, "Нельзя изменить доступ администратора");
        var person = await db.Users.SingleOrDefaultAsync(x => x.Id == id);
        if (person == null) return ApiResponse<bool>.NotFound();
        person.LockoutEnd = locked ? DateTimeOffset.UtcNow.AddYears(1) : null;
        await db.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("admin/reports/{id:int}")]
    public async Task<ApiResponse<bool>> Resolve(int id) =>
        ApiResponse<bool>.Ok(await db.Reports.Where(x => x.Id == id).ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, ModerationStatus.Reviewed)) == 1);

    [Authorize(Roles = "Admin")]
    [HttpPost("admin/close/{id:int}")]
    public async Task<ApiResponse<bool>> Close(int id)
    {
        if (await db.Handovers.AnyAsync(x => x.ListingId == id)) return ApiResponse<bool>.Fail(409, "Есть запись о передаче");
        await db.BookListings.Where(x => x.Id == id).ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, ListingStatus.Closed));
        await cache.EvictByTagAsync("BookListing", default);
        return ApiResponse<bool>.Ok(true);
    }
}
