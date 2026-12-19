using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Responses;
using Domain.Entities;

namespace Application.Services;

public class CategoryService(ICategoryRepository repository) : ICategoryService
{
    public async Task<ApiResponse<List<CategoryDto>>> GetAllAsync(CategoryFilter filter)
    {
        var data = await repository.GetAllAsync(filter);
        return ApiResponse<List<CategoryDto>>.Ok(data.Select(x => new CategoryDto { Id = x.Id, Name = x.Name, Description = x.Description, CreatedAt = x.CreatedAt }).ToList());
    }

    public async Task<ApiResponse<CategoryDto>> GetByIdAsync(int id)
    {
        var x = await repository.GetByIdAsync(id);
        return x == null
            ? ApiResponse<CategoryDto>.NotFound()
            : ApiResponse<CategoryDto>.Ok(new CategoryDto { Id = x.Id, Name = x.Name, Description = x.Description, CreatedAt = x.CreatedAt });
    }

    public async Task<ApiResponse<int>> CreateAsync(CreateCategoryDto dto)
    {
        var entity = await repository.AddAsync(new Category { Name = dto.Name, Description = dto.Description });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateCategoryDto dto)
    {
        var ok = await repository.UpdateAsync(new Category { Id = id, Name = dto.Name, Description = dto.Description });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var ok = await repository.DeleteAsync(id);
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }
}
