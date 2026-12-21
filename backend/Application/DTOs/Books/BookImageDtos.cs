using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateBookImageDto : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (!ImageLink.Valid(Url)) yield return new ValidationResult("Проверь ссылку на фото");
    }

    [Range(1, int.MaxValue)]
    public int BookListingId { get; set; }
    [Required, MaxLength(2048)]
    public string Url { get; set; } = "";
}

public class BookImageDto : CreateBookImageDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookImageFilter
{
    [Range(1, int.MaxValue)]
    public int? BookListingId { get; set; }
    [MaxLength(2048)]
    public string? Url { get; set; }
}
