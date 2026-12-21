using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateBookDto : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Year < 0 || Year > DateTime.UtcNow.Year + 1)
            yield return new ValidationResult("Проверь год издания", [nameof(Year)]);
    }

    [MaxLength(500)]
    public string AuthorName { get; set; } = "";
    [Required, MaxLength(250)]
    public string Title { get; set; } = "";
    [MaxLength(5000)]
    public string Description { get; set; } = "";
    [MaxLength(500)]
    public string Isbn { get; set; } = "";
    [MaxLength(70)]
    public string Language { get; set; } = "";
    public int Year { get; set; }
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
    [Range(1, int.MaxValue)]
    public int GenreId { get; set; }
}

public class BookDto : CreateBookDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookFilter
{
    [MaxLength(250)]
    public string? Title { get; set; }
    [MaxLength(5000)]
    public string? Description { get; set; }
    [MaxLength(500)]
    public string? Isbn { get; set; }
    [MaxLength(70)]
    public string? Language { get; set; }
    [Range(1, int.MaxValue)]
    public int? CategoryId { get; set; }
    [Range(1, int.MaxValue)]
    public int? GenreId { get; set; }
}
