using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces.Services;

public interface IBookAuthorService
{
    Task<ApiResponse<List<BookAuthorDto>>> GetAllAsync(BookAuthorFilter filter);
    Task<ApiResponse<BookAuthorDto>> GetByIdAsync(int id);
    Task<ApiResponse<int>> CreateAsync(CreateBookAuthorDto dto);
    Task<ApiResponse<bool>> UpdateAsync(int id, CreateBookAuthorDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
