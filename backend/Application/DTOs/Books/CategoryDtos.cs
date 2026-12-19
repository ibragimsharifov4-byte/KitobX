namespace Application.DTOs;

public class CreateCategoryDto
{
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
}

public class CategoryDto : CreateCategoryDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CategoryFilter
{
    public string? Name { get; set; }
    public string? Description { get; set; }
}
