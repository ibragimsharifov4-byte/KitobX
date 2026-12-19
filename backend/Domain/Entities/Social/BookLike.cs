using Domain.Interfaces;

namespace Domain.Entities;

public class BookLike : IEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public int BookId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public AppUser User { get; set; } = null!;
    public Book Book { get; set; } = null!;
}
