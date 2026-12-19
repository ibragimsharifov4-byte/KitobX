using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IBookLikeService
{
    Task<ApiResponse<List<BookLikeDto>>> GetAllAsync(BookLikeFilter filter);
    Task<ApiResponse<BookLikeDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateBookLikeDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateBookLikeDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
