using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Application.DTOs;
using Application.Interfaces.Services;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookImagesController(IBookImageService service, IOutputCacheStore cache, KitobXDbContext db, CurrentUser user) : ControllerBase
{
    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "BookImage" })]
    [HttpGet]
    public Task<ApiResponse<List<BookImageDto>>> GetAll([FromQuery] BookImageFilter filter) => service.GetAllAsync(filter);

    [AllowAnonymous]
    [OutputCache(Duration = 60, Tags = new[] { "BookImage" })]
    [HttpGet("{id:int}")]
    public Task<ApiResponse<BookImageDto>> GetById(int id) => service.GetByIdAsync(id);

    private static string? Extension(IFormFile file)
    {
        if (file.Length < 12 || file.Length > 6 * 1024 * 1024) return null;
        using var stream = file.OpenReadStream();
        Span<byte> header = stackalloc byte[12];
        stream.ReadExactly(header);
        if (header[0] == 255 && header[1] == 216 && header[2] == 255) return ".jpg";
        if (header[0] == 137 && header[1..4].SequenceEqual("PNG"u8)) return ".png";
        if (header[..4].SequenceEqual("RIFF"u8) && header[8..].SequenceEqual("WEBP"u8)) return ".webp";
        return null;
    }

    [HttpPost("upload")]
    public async Task<ApiResponse<int>> Upload([FromForm] int bookListingId, IFormFile file)
    {
        var ext = Extension(file);
        if (ext == null) return ApiResponse<int>.Fail(400, "Выбери JPG, PNG или WEBP до 6 МБ");
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlInterpolatedAsync($"SELECT pg_advisory_xact_lock(22, {bookListingId})");
        if (!await db.BookListings.AnyAsync(x => x.Id == bookListingId && x.UserId == user.Id) ||
            await db.BookImages.CountAsync(x => x.BookListingId == bookListingId) >= 5)
            return ApiResponse<int>.Fail(400, "До пяти фото своего объявления");
        var name = $"{Guid.NewGuid()}{ext}";
        var path = Path.Combine("wwwroot", "uploads", name);
        using (var stream = System.IO.File.Create(path)) await file.CopyToAsync(stream);
        var response = await service.CreateAsync(new CreateBookImageDto { BookListingId = bookListingId, Url = "/uploads/" + name });
        if (response.StatusCode >= 400) System.IO.File.Delete(path);
        await tx.CommitAsync();
        await cache.EvictByTagAsync("BookImage", default);
        return response;
    }

    [HttpPost("avatar")]
    public async Task<ApiResponse<string>> Avatar(IFormFile file)
    {
        var ext = Extension(file);
        if (ext == null) return ApiResponse<string>.Fail(400, "Выбери JPG, PNG или WEBP до 6 МБ");
        var name = $"{Guid.NewGuid()}{ext}";
        using var stream = System.IO.File.Create(Path.Combine("wwwroot", "uploads", name));
        await file.CopyToAsync(stream);
        return ApiResponse<string>.Ok("/uploads/" + name);
    }

    [HttpPost("chat/{id:int}")]
    public async Task<ApiResponse<bool>> Photo(int id, IFormFile file)
    {
        var ext = Extension(file);
        if (ext == null) return ApiResponse<bool>.Fail(400, "Выбери JPG, PNG или WEBP до 6 МБ");
        if (!await db.ConversationParticipants.AnyAsync(x => x.UserId == user.Id && x.ConversationId == id))
            return ApiResponse<bool>.Fail(403, "Нет доступа");
        var name = $"{Guid.NewGuid()}{ext}";
        var folder = Path.Combine("chat-photos");
        Directory.CreateDirectory(folder);
        using (var stream = System.IO.File.Create(Path.Combine(folder, name))) await file.CopyToAsync(stream);
        db.Messages.Add(new Domain.Entities.Message { SenderId = user.Id, ConversationId = id, Type = Domain.Enums.MessageType.Image, Text = name });
        await db.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true);
    }

    [HttpGet("chat/{id:int}")]
    public async Task<IActionResult> Show(int id)
    {
        var msg = await db.Messages.FirstOrDefaultAsync(m => m.Id == id && m.Type == Domain.Enums.MessageType.Image &&
            db.ConversationParticipants.Any(p => p.UserId == user.Id && p.ConversationId == m.ConversationId));
        if (msg == null || !Guid.TryParseExact(Path.GetFileNameWithoutExtension(msg.Text), "D", out _) ||
            Path.GetExtension(msg.Text) is not (".jpg" or ".png" or ".webp")) return NotFound();
        var file = Path.Combine(Directory.GetCurrentDirectory(), "chat-photos", Path.GetFileName(msg.Text));
        if (!System.IO.File.Exists(file)) return NotFound();
        return PhysicalFile(file, Path.GetExtension(file) == ".jpg" ? "image/jpeg" : "image/" + Path.GetExtension(file)[1..]);
    }

    [HttpPost]
    public async Task<ApiResponse<int>> Create(CreateBookImageDto dto)
    {
        var response = await service.CreateAsync(dto);
        await cache.EvictByTagAsync("BookImage", default);
        return response;
    }

    [HttpPut("{id:int}")]
    public async Task<ApiResponse<bool>> Update(int id, CreateBookImageDto dto)
    {
        var response = await service.UpdateAsync(id, dto);
        await cache.EvictByTagAsync("BookImage", default);
        return response;
    }

    [HttpDelete("{id:int}")]
    public async Task<ApiResponse<bool>> Delete(int id)
    {
        var response = await service.DeleteAsync(id);
        await cache.EvictByTagAsync("BookImage", default);
        return response;
    }
}
