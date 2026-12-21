using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateGenreDto
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = "";
}

public class GenreDto : CreateGenreDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class GenreFilter
{
    [MaxLength(150)]
    public string? Name { get; set; }
}
