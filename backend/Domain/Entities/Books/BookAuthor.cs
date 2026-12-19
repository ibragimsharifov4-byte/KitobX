using Domain.Interfaces;

namespace Domain.Entities;

public class BookAuthor : IEntity
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int AuthorId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Book Book { get; set; } = null!;
    public Author Author { get; set; } = null!;
}
