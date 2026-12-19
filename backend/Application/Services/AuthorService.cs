using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class AuthorService(IAuthorRepository repository) : IAuthorService
{
    public async Task<ApiResponse<List<AuthorDto>>> GetAllAsync(AuthorFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<AuthorDto>>.Ok(data.Select(x => new AuthorDto { Id = x.Id, FullName = x.FullName, Biography = x.Biography, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<AuthorDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<AuthorDto>.NotFound()
            : ApiResponse<AuthorDto>.Ok(new AuthorDto { Id = x.Id, FullName = x.FullName, Biography = x.Biography, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateAuthorDto dto)
    {
        var entity = await repository.AddAsync(new Author { FullName = dto.FullName, Biography = dto.Biography });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateAuthorDto dto)
    {
        var ok = await repository.UpdateAsync(new Author { Id = id, FullName = dto.FullName, Biography = dto.Biography });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
