using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateReviewDto
{
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }
    [MaxLength(500)]
    public string? UserId { get; set; }
    [Required, MaxLength(4000)]
    public string Text { get; set; } = "";
    [Range(1, 5)]
    public int Rating { get; set; }
}

public class ReviewDto : CreateReviewDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ReviewFilter
{
    [Range(1, int.MaxValue)]
    public int? BookId { get; set; }
    [MaxLength(500)]
    public string? UserId { get; set; }
    [MaxLength(4000)]
    public string? Text { get; set; }
}
