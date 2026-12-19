using Domain.Interfaces;

namespace Domain.Entities;

public class Genre : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
