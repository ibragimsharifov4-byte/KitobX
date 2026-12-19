namespace Application.DTOs;

public class CreateBookDto
{
    public string AuthorName { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Isbn { get; set; } = "";
    public string Language { get; set; } = "";
    public int Year { get; set; }
    public int CategoryId { get; set; }
    public int GenreId { get; set; }
}

public class BookDto : CreateBookDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookFilter
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Isbn { get; set; }
    public string? Language { get; set; }
    public int? CategoryId { get; set; }
    public int? GenreId { get; set; }
}
