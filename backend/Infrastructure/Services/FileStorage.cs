using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services;

public interface IFileStorageService
{
    Task Save(string key, Stream content);
    Task<byte[]?> Read(string key);
    Task Delete(string key);
}

public class LocalStorageService : IFileStorageService
{
    static string PathFor(string key) => key.StartsWith("uploads/") ? Path.Combine("wwwroot", key) : key;

    public async Task Save(string key, Stream content)
    {
        var path = PathFor(key);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await using var target = File.Create(path);
        await content.CopyToAsync(target);
    }

    public async Task<byte[]?> Read(string key)
    {
        var path = PathFor(key);
        return File.Exists(path) ? await File.ReadAllBytesAsync(path) : null;
    }

    public Task Delete(string key)
    {
        File.Delete(PathFor(key));
        return Task.CompletedTask;
    }
}

public class SupabaseStorageService(HttpClient client, IConfiguration config) : IFileStorageService
{
    HttpRequestMessage Request(HttpMethod method, string key)
    {
        var request = new HttpRequestMessage(method, $"storage/v1/object/{config["Supabase:Bucket"]}/{key}");
        var secret = config["Supabase:ServiceRoleKey"]!;
        request.Headers.Add("apikey", secret);
        if (!secret.StartsWith("sb_secret_"))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", secret);
        return request;
    }

    public async Task Save(string key, Stream content)
    {
        using var request = Request(HttpMethod.Post, key);
        using var bytes = new MemoryStream();
        await content.CopyToAsync(bytes);
        request.Content = new ByteArrayContent(bytes.ToArray());
        request.Content.Headers.ContentType = new MediaTypeHeaderValue(ContentType(key));
        using var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }

    public static string ContentType(string key) => Path.GetExtension(key) switch
    {
        ".jpg" => "image/jpeg", ".png" => "image/png", ".webp" => "image/webp",
        _ => throw new ArgumentException("Unsupported image")
    };

    public async Task<byte[]?> Read(string key)
    {
        using var request = Request(HttpMethod.Get, "authenticated/" + key);
        using var response = await client.SendAsync(request);
        if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.BadRequest) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsByteArrayAsync();
    }

    public async Task Delete(string key)
    {
        using var request = Request(HttpMethod.Delete, key);
        using var response = await client.SendAsync(request);
        if (response.StatusCode != HttpStatusCode.NotFound) response.EnsureSuccessStatusCode();
    }
}
