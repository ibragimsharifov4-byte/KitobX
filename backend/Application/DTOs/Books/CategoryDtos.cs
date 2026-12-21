using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateCategoryDto
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = "";
    [MaxLength(5000)]
    public string Description { get; set; } = "";
}

public class CategoryDto : CreateCategoryDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CategoryFilter
{
    [MaxLength(150)]
    public string? Name { get; set; }
    [MaxLength(5000)]
    public string? Description { get; set; }
}
