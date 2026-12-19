using Domain.Interfaces;

namespace Domain.Entities;

public class Review : IEntity
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string UserId { get; set; } = "";
    public string Text { get; set; } = "";
    public int Rating { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Book Book { get; set; } = null!;
    public AppUser User { get; set; } = null!;
}
