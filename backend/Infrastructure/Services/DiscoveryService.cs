using Domain.Enums;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Application.Responses;

namespace Infrastructure.Services;

public class DiscoveryService(KitobXDbContext db, CurrentUser user)
{
    public async Task<object> Stats(int days, CancellationToken ct)
    {
        var start = DateTime.UtcNow.AddDays(-Math.Clamp(days, 1, 365));
        var ads = db.BookListings.Where(x => x.UserId == user.Id);
        var deals = db.Handovers.Where(x => x.OwnerId == user.Id && x.ConfirmedAt >= start);
        return new {
            followers = await db.SavedSearches.CountAsync(x => x.SellerId == user.Id, ct),
            completed = await deals.CountAsync(ct),
            daily = await deals.GroupBy(x => x.ConfirmedAt!.Value.Date).Select(g => new { day = g.Key, count = g.Count() }).OrderBy(x => x.day).ToListAsync(ct),
            listings = await ads.OrderByDescending(x => x.ViewsCount).ThenBy(x => x.Id).Select(x => new {
                x.Id, x.Book.Title, x.ViewsCount,
                favorites = db.Favorites.Count(f => f.BookListingId == x.Id && f.CreatedAt >= start),
                holds = db.Reservations.Count(r => r.ListingId == x.Id && r.CreatedAt >= start),
                deals = deals.Count(d => d.ListingId == x.Id)
            }).ToListAsync(ct)
        };
    }

    public Task<List<string>> Suggest(string q, CancellationToken ct) =>
        db.BookListings.Where(x => x.Status == ListingStatus.Active && q.Length >= 2 &&
            (x.Book.Title.ToLower().Contains(q.ToLower()) || x.Book.AuthorName.ToLower().Contains(q.ToLower()) || x.Book.Isbn == q))
            .OrderByDescending(x => x.ViewsCount).ThenBy(x => x.Id).Select(x => x.Book.Title).Take(8).ToListAsync(ct);

    public record Edge(string From, string To, int Listing, string Title);
    public record Match(string Key, Edge[] Steps);

    public static List<Match> FindCycles(List<Edge> edges, string me)
    {
        var graph = edges.ToLookup(x => x.From);
        var found = new Dictionary<string, Match>();
        var path = new List<Edge>();
        var limit = 20000;
        void Visit(string owner)
        {
            foreach (var edge in graph[owner])
            {
                if (--limit < 0 || found.Count >= 30) return;
                if (edge.From == edge.To || path.Any(x => x.From == edge.To && edge.To != me)) continue;
                path.Add(edge);
                if (edge.To == me)
                {
                    var first = path.FindIndex(x => x.Listing == path.Min(y => y.Listing));
                    var key = string.Join("-", path.Skip(first).Concat(path.Take(first)).Select(x => x.Listing));
                    found.TryAdd(key, new Match(key, path.ToArray()));
                }
                else if (path.Count < 4) Visit(edge.To);
                path.RemoveAt(path.Count - 1);
            }
        }
        Visit(me);
        return found.Values.ToList();
    }

    private async Task<List<Match>> Matches(CancellationToken ct)
    {
        var ads = db.BookListings.Where(a => a.Status == ListingStatus.Active &&
            (a.Type == ListingType.Exchange || a.Type == ListingType.SaleAndExchange) &&
            !db.Reservations.Any(r => r.ListingId == a.Id && r.ClosedAt == null && r.ExpiresAt > DateTime.UtcNow));
        var edges = await (from wish in db.Wishes from ad in ads
            where wish.UserId != ad.UserId && ad.Book.Title.ToLower().Contains(wish.Title.ToLower())
            orderby ad.Id, wish.Id
            select new Edge(wish.UserId, ad.UserId, ad.Id, ad.Book.Title)).Take(2000).ToListAsync(ct);
        return FindCycles(edges, user.Id);
    }

    public async Task<object> Cycles(CancellationToken ct)
    {
        var matches = await Matches(ct);
        var keys = matches.Select(x => x.Key).ToArray();
        var votes = await db.ExchangeVotes.Where(x => keys.Contains(x.Cycle)).ToListAsync(ct);
        return matches.Where(m => !votes.Any(v => v.Cycle == m.Key && !v.Accepted)).Select(m => new {
            m.Key, titles = m.Steps.Select(x => x.Title), listingId = m.Steps[0].Listing,
            accepted = votes.Count(x => x.Cycle == m.Key), mine = votes.Any(x => x.Cycle == m.Key && x.UserId == user.Id)
        });
    }

    public async Task<ApiResponse<bool>> Vote(string key, bool accept, CancellationToken ct)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(39,hashtext({key}))", ct);
        var match = (await Matches(ct)).FirstOrDefault(x => x.Key == key);
        if (match == null) return ApiResponse<bool>.NotFound();
        var votes = await db.ExchangeVotes.Where(x => x.Cycle == key).ToListAsync(ct);
        if (votes.Any(x => !x.Accepted || x.UserId == user.Id)) return ApiResponse<bool>.Fail(409, "Заявка недоступна");
        db.ExchangeVotes.Add(new ExchangeVote { Cycle = key, UserId = user.Id, Accepted = accept });
        var text = !accept ? "Обмен отклонён" : votes.Count + 1 == match.Steps.Length ? "Все участники согласны на обмен" : "Новое согласие на обмен";
        foreach (var step in match.Steps)
            db.Notifications.Add(new Notification { UserId = step.From, Text = $"{text} · {step.Title} · №{step.Listing}" });
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return ApiResponse<bool>.Ok(true);
    }
}
