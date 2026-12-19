namespace Application.DTOs;

public class CreateReviewDto
{
    public int BookId { get; set; }
    public string? UserId { get; set; }
    public string Text { get; set; } = "";
    public int Rating { get; set; }
}

public class ReviewDto : CreateReviewDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ReviewFilter
{
    public int? BookId { get; set; }
    public string? UserId { get; set; }
    public string? Text { get; set; }
}
