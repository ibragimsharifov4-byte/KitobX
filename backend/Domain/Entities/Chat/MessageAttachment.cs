using Domain.Interfaces;

namespace Domain.Entities;

public class MessageAttachment : IEntity
{
    public int Id { get; set; }
    public int MessageId { get; set; }
    public string FileUrl { get; set; } = "";
    public string FileName { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Message Message { get; set; } = null!;
}
