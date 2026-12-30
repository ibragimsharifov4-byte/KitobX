using Infrastructure.Services;
using Application.DTOs;
using Application.Interfaces.Services;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace WebApi.Controllers;

[ApiController]
[Asp.Versioning.ApiVersion("1.0")]
[Route("api/v1/[controller]")]
[Route("api/[controller]")]
[Authorize]
public class BookImagesController(IBookImageService service, IOutputCacheStore cache, IMediaService media, IFileStorageService storage) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public Task<ApiResponse<List<BookImageDto>>> GetAll([FromQuery] BookImageFilter filter) => service.GetAllAsync(filter);

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public Task<ApiResponse<BookImageDto>> GetById(int id) => service.GetByIdAsync(id);

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
    [HttpPost("upload")]
    public async Task<ApiResponse<int>> Upload([FromForm] int bookListingId, IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        return await media.Upload(bookListingId, stream);
    }

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
    [HttpPost("avatar")]
    public async Task<ApiResponse<string>> Avatar(IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        return await media.Avatar(stream);
    }

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
    [HttpPost("chat/{id:int}")]
    public async Task<ApiResponse<bool>> Photo(int id, IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        return await media.Photo(id, stream);
    }

    [HttpGet("chat/{id:int}")]
    public async Task<IActionResult> Show(int id)
    {
        var file = await media.Show(id);
        if (file == null) return NotFound();
        var bytes = await storage.Read(file);
        Response.Headers.CacheControl = "private, no-store";
        return bytes == null ? NotFound() : File(bytes, SupabaseStorageService.ContentType(file));
    }

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
    [HttpPost("publish")]
    [RequestSizeLimit(32 * 1024 * 1024)]
    public async Task<ApiResponse<int>> Publish([FromForm] Publication form)
    {
        var streams = new List<Stream>();
        try
        {
            if (form.Photos.Count > 5 || form.Photos.Any(x => x.Length > 6291456))
                return ApiResponse<int>.Fail(400, "До пяти фото по 6 МБ");
            foreach (var file in form.Photos)
            {
                var stream = new MemoryStream();
                streams.Add(stream);
                await file.CopyToAsync(stream);
                stream.Position = 0;
            }
            return await media.Publish(form.Listing, form.Book, form.Cover, streams);
        }
        finally { foreach (var stream in streams) await stream.DisposeAsync(); }
    }

    public class Publication
    {
        public CreateBookListingDto Listing { get; set; } = new();
        public CreateBookDto? Book { get; set; }
        public string? Cover { get; set; }
        public List<IFormFile> Photos { get; set; } = [];
    }

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
    [HttpPost]
    public async Task<ApiResponse<int>> Create(CreateBookImageDto dto)
    {
        var response = await service.CreateAsync(dto);
        await cache.EvictByTagAsync("BookImage", default);
        return response;
    }

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("uploads")]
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
