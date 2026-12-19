using Domain.Interfaces;

namespace Domain.Entities;

public class BookImage : IEntity
{
    public int Id { get; set; }
    public int BookListingId { get; set; }
    public string Url { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public BookListing BookListing { get; set; } = null!;
}
