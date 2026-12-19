using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class GenreService(IGenreRepository repository) : IGenreService
{
    public async Task<ApiResponse<List<GenreDto>>> GetAllAsync(GenreFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<GenreDto>>.Ok(data.Select(x => new GenreDto { Id = x.Id, Name = x.Name, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<GenreDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<GenreDto>.NotFound()
            : ApiResponse<GenreDto>.Ok(new GenreDto { Id = x.Id, Name = x.Name, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateGenreDto dto)
    {
        var entity = await repository.AddAsync(new Genre { Name = dto.Name });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateGenreDto dto)
    {
        var ok = await repository.UpdateAsync(new Genre { Id = id, Name = dto.Name });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
