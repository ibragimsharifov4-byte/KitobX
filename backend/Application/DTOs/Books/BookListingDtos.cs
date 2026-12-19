using Domain.Enums;
namespace Application.DTOs;

public class CreateBookListingDto
{
    public int BookId { get; set; }
    public string? UserId { get; set; }
    public decimal Price { get; set; }
    public string District { get; set; } = "";
    public string City { get; set; } = "";
    public string Phone { get; set; } = "";
    public string WhatsApp { get; set; } = "";
    public BookCondition Condition { get; set; }
    public ListingType Type { get; set; }
    public ListingStatus Status { get; set; }
}

public class BookListingDto : CreateBookListingDto
{
    public int Id { get; set; }
    public int ViewsCount { get; set; }
    public int LikesCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookListingFilter
{
    public int? BookId { get; set; }
    public string? UserId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? City { get; set; }
    public BookCondition? Condition { get; set; }
    public ListingType? Type { get; set; }
    public ListingStatus? Status { get; set; }
}
