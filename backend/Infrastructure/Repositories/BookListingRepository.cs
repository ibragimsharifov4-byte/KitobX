using Application.Responses;
using Application.DTOs;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookListingRepository(KitobXDbContext db, CurrentUser user) : IBookListingRepository
{
    private IQueryable<BookListing> Visible() => db.BookListings.AsNoTracking()
        .Where(x => x.Status <= ListingStatus.Reserved || x.UserId == user.Id || user.IsAdmin);

    private IQueryable<BookListing> Query(BookListingFilter filter)
    {
        var query = Visible();
        if (filter.BookId != null) query = query.Where(x => x.BookId == filter.BookId);
        if (filter.UserId != null) query = query.Where(x => x.UserId == filter.UserId);
        if (filter.MinPrice != null) query = query.Where(x => x.Price >= filter.MinPrice);
        if (filter.MaxPrice != null) query = query.Where(x => x.Price <= filter.MaxPrice);
        if (!string.IsNullOrWhiteSpace(filter.City)) query = query.Where(x => EF.Functions.ILike(x.City, $"%{filter.City}%"));
        if (filter.Condition != null) query = query.Where(x => x.Condition == filter.Condition);
        if (filter.Type != null) query = query.Where(x => x.Type == filter.Type || (x.Type == ListingType.SaleAndExchange && filter.Type != ListingType.Free));
        if (filter.Status != null) query = query.Where(x => x.Status == filter.Status);
        if (filter.PublicOnly) query = query.Where(x => x.Status <= ListingStatus.Reserved);
        if (filter.Id != null) query = query.Where(x => x.Id == filter.Id);
        if (filter.CategoryId != null) query = query.Where(x => x.Book.CategoryId == filter.CategoryId);
        if (filter.GenreId != null) query = query.Where(x => x.Book.GenreId == filter.GenreId);
        if (filter.Language != null) query = query.Where(x => x.Book.Language == filter.Language);
        if (filter.District != null) query = query.Where(x => EF.Functions.ILike(x.District, "%" + filter.District + "%"));
        if (filter.Title != null) query = query.Where(x => EF.Functions.ILike(x.Book.Title, "%" + filter.Title + "%"));
        if (filter.Author != null) query = query.Where(x => EF.Functions.ILike(x.Book.AuthorName, "%" + filter.Author + "%") ||
            db.BookAuthors.Any(b => b.BookId == x.BookId && EF.Functions.ILike(b.Author.FullName, "%" + filter.Author + "%")));
        if (filter.Search != null)
        {
            var needle = filter.Search.Trim();
            var term = "%" + filter.Search.Trim() + "%";
            query = query.Where(x => x.Book.Isbn == needle || EF.Functions.TrigramsAreSimilar(x.Book.Title, needle) || EF.Functions.TrigramsAreSimilar(x.Book.AuthorName, needle) || EF.Functions.ILike(x.Book.Title, term) || EF.Functions.ILike(x.Book.AuthorName, term) ||
                db.BookAuthors.Any(b => b.BookId == x.BookId && EF.Functions.ILike(b.Author.FullName, term)));
        }
        return query;
    }

    public Task<PagedResponse<BookListingDto>> PageAsync(BookListingFilter filter, PaginationFilter page, CancellationToken ct)
    {
        var query = Query(filter);
        var me = user.Id;
        if (filter.Sort == "following") query = query.Where(x => x.Status == ListingStatus.Active && db.SavedSearches.Any(a => a.UserId == me && a.SellerId == x.UserId));
        var seen = db.BookViews.Where(v => v.UserId == me);
        if (filter.Sort == "history") query = query.Where(x => me != "" && seen.Any(v => v.BookId == x.BookId));
        if (filter.Sort == "personal")
            query = query.Where(x => me != "" && x.UserId != me && x.Status == ListingStatus.Active &&
                !db.Reservations.Any(r => r.ListingId == x.Id && r.ClosedAt == null && r.ExpiresAt > DateTime.UtcNow));
        return (filter.Sort switch {
            "history" => query.OrderByDescending(x => seen.Where(v => v.BookId == x.BookId).Max(v => v.CreatedAt)).ThenByDescending(x => x.Id),
            "personal" => query.OrderByDescending(x =>
                (db.Favorites.Any(f => f.UserId == me && f.BookListing.Book.GenreId == x.Book.GenreId) ? 4 : 0) +
                (seen.Any(v => v.Book.GenreId == x.Book.GenreId) ? 2 : 0) +
                (db.UserProfiles.Any(p => p.UserId == me && p.City != "" && p.City == x.City) ? 1 : 0))
                .ThenByDescending(x => x.ViewsCount).ThenByDescending(x => x.Id),
            "low" => query.OrderBy(x => x.Price).ThenByDescending(x => x.Id),
            "high" => query.OrderByDescending(x => x.Price).ThenByDescending(x => x.Id),
            "popular" => query.OrderByDescending(x => x.ViewsCount).ThenByDescending(x => x.Id),
            _ => query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
        }).Select(x => new BookListingDto { Id = x.Id,
            BookId = x.BookId,
            UserId = x.UserId,
            Price = x.Price,
            City = x.City,
            District = x.District,
            Phone = x.Phone,
            WhatsApp = x.WhatsApp,
            Condition = x.Condition,
            Type = x.Type,
            Status = x.Status,
            ViewsCount = x.ViewsCount,
            LikesCount = db.BookLikes.Count(l => l.BookId == x.BookId),
            Book = new BookDto { Id = x.BookId,
            Title = x.Book.Title,
            AuthorName = x.Book.AuthorName,
            Description = x.Book.Description,
            Year = x.Book.Year,
            CategoryId = x.Book.CategoryId,
            GenreId = x.Book.GenreId,
            Language = x.Book.Language },
            Authors = db.BookAuthors.Where(b => b.BookId == x.BookId).OrderBy(b => b.Id).Select(b => b.Author.FullName).ToList(),
            Photos = db.BookImages.Where(i => i.BookListingId == x.Id).OrderBy(i => i.Id).Select(i => i.Url).Take(5).ToList(),
            CreatedAt = x.CreatedAt }).PageAsync(page, ct);
    }

    public async Task<List<BookListing>> GetAllAsync(BookListingFilter filter)
    {
        var list = await Query(filter).OrderBy(x => x.Id).ToListAsync();
        var ids = list.Select(x => x.BookId).Distinct().ToArray();
        var counts = await db.BookLikes.Where(l => ids.Contains(l.BookId)).GroupBy(l => l.BookId)
            .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(g => g.Key, g => g.Count);
        foreach (var item in list) item.LikesCount = counts.GetValueOrDefault(item.BookId);
        return list;
    }

    public async Task<BookListing?> GetByIdAsync(int id)
    {
        var entity = await Visible().FirstOrDefaultAsync(x => x.Id == id);
        if (entity != null) entity.LikesCount = await db.BookLikes.CountAsync(x => x.BookId == entity.BookId);
        return entity;
    }

    public async Task<BookListing> AddAsync(BookListing entity)
    {
        if (!user.IsAdmin || entity.UserId == "") entity.UserId = user.Id;
        entity.Status = ListingStatus.Active;
        if (!await db.Books.AnyAsync(b => b.Id == entity.BookId)) throw new System.ComponentModel.DataAnnotations.ValidationException();
        var title = await db.Books.Where(b => b.Id == entity.BookId).Select(b => b.Title).SingleAsync();
        var readers = await db.Wishes.Where(w => w.UserId != entity.UserId && title.ToLower().Contains(w.Title.ToLower()))
            .Select(w => w.UserId).Distinct().ToListAsync();
        var book = await db.Books.Where(b => b.Id == entity.BookId).Select(b => new { b.AuthorName, b.Isbn }).SingleAsync();
        var text = $"{title} {book.AuthorName} {book.Isbn}".ToLower();
        var subscribers = await db.SavedSearches.Where(x => !x.Paused && x.UserId != entity.UserId &&
            (x.SellerId == entity.UserId || (x.SellerId == null && text.Contains(x.Term.ToLower()) &&
            (x.City == "" || x.City == entity.City) && (x.MaxPrice == null || entity.Price <= x.MaxPrice))))
            .Select(x => x.UserId).Distinct().ToListAsync();
        foreach (var reader in subscribers.Except(readers))
            db.Notifications.Add(new Notification { UserId = reader, Text = $"По подписке · {title} · {entity.City}" });
        foreach (var reader in readers)
            db.Notifications.Add(new Notification { UserId = reader, Text = $"Книга из списка желаний в продаже или обмене · {title} · {entity.City}" });
        db.BookListings.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> UpdateAsync(BookListing entity)
    {
        var me = user.Id;
        if (!await db.BookListings.Where(x => x.UserId == me).AnyAsync(x => x.Id == entity.Id)) return false;
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(21, {entity.Id})");
        if (await db.BookListings.AnyAsync(x => x.Id == entity.Id && x.Status == ListingStatus.Exchanged)) return false;
        if (await db.Reservations.AnyAsync(x => x.ListingId == entity.Id && x.ClosedAt == null && x.ExpiresAt > DateTime.UtcNow)) return false;
        if (entity.Status is not (ListingStatus.Active or ListingStatus.Reserved or ListingStatus.Closed) ||
            await db.Handovers.AnyAsync(h => h.ListingId == entity.Id)) return false;
        var old = await db.BookListings.Where(x => x.Id == entity.Id).Select(x => x.Price).SingleAsync();
        if (old != entity.Price)
            db.PriceChanges.Add(new PriceChange { ListingId = entity.Id, OldPrice = old, NewPrice = entity.Price });
        db.BookListings.Update(entity);
        db.Entry(entity).Property(x => x.BookId).IsModified = false;
        db.Entry(entity).Property(x => x.CreatedAt).IsModified = false;
        db.Entry(entity).Property(x => x.UserId).IsModified = false;
        db.Entry(entity).Property(x => x.ViewsCount).IsModified = false;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return true;
    }

    public async Task<bool> AddViewAsync(int id)
    {
        var listing = Visible().Where(x => x.Id == id);
        if (await listing.ExecuteUpdateAsync(s => s.SetProperty(x => x.ViewsCount, x => x.ViewsCount + 1)) == 0) return false;
        if (user.Id != "")
        {
            var bookId = await listing.Select(x => x.BookId).FirstOrDefaultAsync();
            if (bookId != 0)
            {
                db.BookViews.Add(new BookView { BookId = bookId, UserId = user.Id });
                await db.SaveChangesAsync();
            }
        }
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var me = user.Id;
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(21, {id})");
        if (await db.BookListings.AnyAsync(x => x.Id == id && x.Status == ListingStatus.Exchanged)) return false;
        if (await db.Reservations.AnyAsync(x => x.ListingId == id && x.ClosedAt == null && x.ExpiresAt > DateTime.UtcNow)) return false;
        if (await db.Handovers.AnyAsync(x => x.ListingId == id)) return false;
        var count = await db.BookListings.Where(x => x.UserId == me && x.Id == id).ExecuteDeleteAsync();
        await tx.CommitAsync();
        return count > 0;
    }
}
