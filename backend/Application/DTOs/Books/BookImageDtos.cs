namespace Application.DTOs;

public class CreateBookImageDto
{
    public int BookListingId { get; set; }
    public string Url { get; set; } = "";
}

public class BookImageDto : CreateBookImageDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookImageFilter
{
    public int? BookListingId { get; set; }
    public string? Url { get; set; }
}
