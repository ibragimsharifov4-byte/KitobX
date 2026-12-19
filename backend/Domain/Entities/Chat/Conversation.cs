using Domain.Interfaces;

namespace Domain.Entities;

public class Conversation : IEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
