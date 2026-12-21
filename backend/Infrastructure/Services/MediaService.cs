using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Application.DTOs;
using Application.Interfaces.Services;
using Application.Responses;
using Microsoft.AspNetCore.OutputCaching;
using SkiaSharp;

namespace Infrastructure.Services;

public class MediaService(IBookImageService service, IBookService books, IBookListingService listings,
    IOutputCacheStore cache, KitobXDbContext db, CurrentUser user) : IMediaService
{
    public static async Task<string?> Extension(Stream file)
    {
        if (!file.CanSeek || file.Length < 12 || file.Length > 6 * 1024 * 1024) return null;
        var bytes = new byte[(int)file.Length];
        await file.ReadExactlyAsync(bytes);
        file.Position = 0;
        using var data = SKData.CreateCopy(bytes);
        using var codec = SKCodec.Create(data);
        if (codec == null) return null;
        var info = codec.Info;
        if (info.Width > 8192 || info.Height > 8192 || (long)info.Width * info.Height > 24000000) return null;
        var ext = codec.EncodedFormat switch {
            SKEncodedImageFormat.Jpeg => ".jpg", SKEncodedImageFormat.Png => ".png",
            SKEncodedImageFormat.Webp => ".webp", _ => null
        };
        if (ext == null) return null;
        using var bitmap = new SKBitmap(info.Width, info.Height);
        return codec.GetPixels(bitmap.Info, bitmap.GetPixels()) == SKCodecResult.Success ? ext : null;
    }

    public async Task<ApiResponse<int>> Upload(int bookListingId, Stream file)
    {
        var ext = await Extension(file);
        if (ext == null) return ApiResponse<int>.Fail(400, "Выбери JPG, PNG или WEBP до 6 МБ");
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(22, {bookListingId})");
        if (!await db.BookListings.AnyAsync(x => x.Id == bookListingId && x.UserId == user.Id) ||
            await db.BookImages.CountAsync(x => x.BookListingId == bookListingId) >= 5)
            return ApiResponse<int>.Fail(400, "До пяти фото своего объявления");
        var name = $"{Guid.NewGuid()}{ext}";
        var path = Path.Combine("wwwroot", "uploads", name);
        try
        {
            await using (var stream = File.Create(path)) await file.CopyToAsync(stream);
            var response = await service.CreateAsync(new CreateBookImageDto { BookListingId = bookListingId, Url = "/uploads/" + name });
            if (response.StatusCode >= 400) { File.Delete(path); return response; }
            await tx.CommitAsync();
            return response;
        }
        catch { File.Delete(path); throw; }
    }

    public async Task<ApiResponse<string>> Avatar(Stream file)
    {
        var ext = await Extension(file);
        if (ext == null) return ApiResponse<string>.Fail(400, "Выбери JPG, PNG или WEBP до 6 МБ");
        var name = $"{Guid.NewGuid()}{ext}";
        var path = Path.Combine("wwwroot", "uploads", name);
        try
        {
            await using var stream = File.Create(path);
            await file.CopyToAsync(stream);
        }
        catch { File.Delete(path); throw; }
        return ApiResponse<string>.Ok("/uploads/" + name);
    }

    public async Task<ApiResponse<bool>> Photo(int id, Stream file)
    {
        var ext = await Extension(file);
        if (ext == null) return ApiResponse<bool>.Fail(400, "Выбери JPG, PNG или WEBP до 6 МБ");
        if (!await db.ConversationParticipants.AnyAsync(x => x.UserId == user.Id && x.ConversationId == id))
            return ApiResponse<bool>.Fail(403, "Нет доступа");
        var name = $"{Guid.NewGuid()}{ext}";
        var folder = Path.Combine("chat-photos");
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, name);
        try
        {
            await using (var stream = File.Create(path)) await file.CopyToAsync(stream);
            db.Messages.Add(new Domain.Entities.Message { SenderId = user.Id, ConversationId = id, Type = Domain.Enums.MessageType.Image, Text = name });
            await db.SaveChangesAsync();
        }
        catch { File.Delete(path); throw; }
        return ApiResponse<bool>.Ok(true);
    }

    public async Task<string?> Show(int id)
    {
        var msg = await db.Messages.FirstOrDefaultAsync(m => m.Id == id && m.Type == Domain.Enums.MessageType.Image &&
            db.ConversationParticipants.Any(p => p.UserId == user.Id && p.ConversationId == m.ConversationId));
        if (msg == null || !Guid.TryParseExact(Path.GetFileNameWithoutExtension(msg.Text), "D", out _) ||
            Path.GetExtension(msg.Text) is not (".jpg" or ".png" or ".webp")) return null;
        var file = Path.Combine(Directory.GetCurrentDirectory(), "chat-photos", Path.GetFileName(msg.Text));
        if (!System.IO.File.Exists(file)) return null;
        return file;
    }

    public async Task<ApiResponse<int>> Publish(CreateBookListingDto listing, CreateBookDto? book, string? cover, List<Stream> photos)
    {
        if (photos.Count > 5 || (photos.Count == 0 && string.IsNullOrWhiteSpace(cover)))
            return ApiResponse<int>.Fail(400, "Нужно от 1 до 5 фотографий");
        var paths = new List<string>();
        try
        {
            foreach (var photo in photos)
            {
                var ext = await Extension(photo);
                if (ext == null) return ApiResponse<int>.Fail(400, "Выбери JPG, PNG или WEBP до 6 МБ");
                var path = Path.Combine("wwwroot", "uploads", Guid.NewGuid() + ext);
                paths.Add(path);
                await using var target = File.Create(path);
                await photo.CopyToAsync(target);
            }
            await using var tx = await db.Database.BeginTransactionAsync();
            if (listing.BookId == 0 && book != null)
            {
                var created = await books.CreateAsync(book);
                if (created.StatusCode >= 400) return created;
                listing.BookId = created.Data;
            }
            if (!await db.Books.AnyAsync(b => b.Id == listing.BookId)) return ApiResponse<int>.NotFound();
            if (paths.Count == 0 && (cover == null || !ImageLink.Valid(cover) ||
                !await db.BookImages.AnyAsync(i => i.BookListing.BookId == listing.BookId && i.Url == cover)))
                return ApiResponse<int>.Fail(400, "Обложка недоступна");
            listing.UserId = user.Id;
            var result = await listings.CreateAsync(listing);
            if (result.StatusCode >= 400) return result;
            var urls = paths.Select(path => "/uploads/" + Path.GetFileName(path)).ToList();
            if (urls.Count == 0) urls.Add(cover!);
            foreach (var url in urls)
                db.BookImages.Add(new Domain.Entities.BookImage { BookListingId = result.Data, Url = url });
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            paths.Clear();
            foreach (var tag in new[] { "Book", "BookListing", "BookImage" }) await cache.EvictByTagAsync(tag, default);
            return result;
        }
        finally { foreach (var path in paths) File.Delete(path); }
    }
}
