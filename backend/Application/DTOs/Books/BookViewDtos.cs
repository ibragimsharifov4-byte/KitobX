namespace Application.DTOs;

public class CreateBookViewDto
{
    public int BookId { get; set; }
    public string? UserId { get; set; }
}

public class BookViewDto : CreateBookViewDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookViewFilter
{
    public int? BookId { get; set; }
    public string? UserId { get; set; }
}
