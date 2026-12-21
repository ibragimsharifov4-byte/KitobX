using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateBookViewDto
{
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }
    [MaxLength(500)]
    public string? UserId { get; set; }
}

public class BookViewDto : CreateBookViewDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookViewFilter
{
    [Range(1, int.MaxValue)]
    public int? BookId { get; set; }
    [MaxLength(500)]
    public string? UserId { get; set; }
}
