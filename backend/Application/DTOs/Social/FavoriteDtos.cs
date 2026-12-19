namespace Application.DTOs;

public class CreateFavoriteDto
{
    public string? UserId { get; set; }
    public int BookListingId { get; set; }
}

public class FavoriteDto : CreateFavoriteDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class FavoriteFilter
{
    public string? UserId { get; set; }
    public int? BookListingId { get; set; }
}
