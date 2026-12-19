using Domain.Interfaces;

namespace Domain.Entities;

public class Author : IEntity
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Biography { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
