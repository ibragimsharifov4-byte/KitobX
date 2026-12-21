using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IMediaService
{
    Task<ApiResponse<int>> Upload(int bookListingId, Stream file);
    Task<ApiResponse<string>> Avatar(Stream file);
    Task<ApiResponse<bool>> Photo(int id, Stream file);
    Task<string?> Show(int id);
    Task<ApiResponse<int>> Publish(CreateBookListingDto listing, CreateBookDto? book, string? cover, List<Stream> photos);
}
