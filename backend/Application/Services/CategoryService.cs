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
        dto.Name = dto.Name.Trim();
        if (dto.Name.Length is < 1 or > 80 || await repository.NameExists(dto.Name, 0))
            return ApiResponse<int>.Fail(400, "Укажи уникальное название до 80 символов");
        var entity = await repository.AddAsync(new Category { Name = dto.Name, Description = dto.Description });
        return ApiResponse<int>.Ok(entity.Id);
    }

    public async Task<ApiResponse<bool>> UpdateAsync(int id, CreateCategoryDto dto)
    {
        dto.Name = dto.Name.Trim();
        if (dto.Name.Length is < 1 or > 80 || await repository.NameExists(dto.Name, id))
            return ApiResponse<bool>.Fail(400, "Укажи уникальное название до 80 символов");
        var ok = await repository.UpdateAsync(new Category { Id = id, Name = dto.Name, Description = dto.Description });
        return ok ? ApiResponse<bool>.Ok(true) : ApiResponse<bool>.NotFound();
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        if (await repository.GetByIdAsync(id) == null) return ApiResponse<bool>.NotFound();
        return await repository.DeleteAsync(id) ? ApiResponse<bool>.Ok(true) :
            ApiResponse<bool>.Fail(409, "В категории есть книги. Сначала перенеси их в другую категорию.");
    }
}
