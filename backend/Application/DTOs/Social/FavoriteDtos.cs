using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateFavoriteDto
{
    [MaxLength(500)]
    public string? UserId { get; set; }
    [Range(1, int.MaxValue)]
    public int BookListingId { get; set; }
}

public class FavoriteDto : CreateFavoriteDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class FavoriteFilter
{
    [MaxLength(500)]
    public string? UserId { get; set; }
    [Range(1, int.MaxValue)]
    public int? BookListingId { get; set; }
}
