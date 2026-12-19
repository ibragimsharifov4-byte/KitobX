using Domain.Interfaces;

namespace Domain.Entities;

public class Favorite : IEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public int BookListingId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public AppUser User { get; set; } = null!;
    public BookListing BookListing { get; set; } = null!;
}
