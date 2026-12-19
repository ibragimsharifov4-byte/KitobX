namespace Application.DTOs;

public class CreateBookAuthorDto
{
    public int BookId { get; set; }
    public int AuthorId { get; set; }
}

public class BookAuthorDto : CreateBookAuthorDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookAuthorFilter
{
    public int? BookId { get; set; }
    public int? AuthorId { get; set; }
}
