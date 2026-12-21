using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateBookLikeDto
{
    [MaxLength(500)]
    public string? UserId { get; set; }
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }
}

public class BookLikeDto : CreateBookLikeDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookLikeFilter
{
    [MaxLength(500)]
    public string? UserId { get; set; }
    [Range(1, int.MaxValue)]
    public int? BookId { get; set; }
}
