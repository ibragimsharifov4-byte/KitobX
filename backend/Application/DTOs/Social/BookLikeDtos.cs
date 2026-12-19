namespace Application.DTOs;

public class CreateBookLikeDto
{
    public string? UserId { get; set; }
    public int BookId { get; set; }
}

public class BookLikeDto : CreateBookLikeDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookLikeFilter
{
    public string? UserId { get; set; }
    public int? BookId { get; set; }
}
