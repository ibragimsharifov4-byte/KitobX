using Domain.Interfaces;

namespace Domain.Entities;

public class Book : IEntity
{
    public int Id { get; set; }
    public string AuthorName { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Isbn { get; set; } = "";
    public string Language { get; set; } = "";
    public int Year { get; set; }
    public int CategoryId { get; set; }
    public int GenreId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Category Category { get; set; } = null!;
    public Genre Genre { get; set; } = null!;
}
