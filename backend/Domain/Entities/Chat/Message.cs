using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class Message : IEntity
{
    public int Id { get; set; }
    public int ConversationId { get; set; }
    public string SenderId { get; set; } = "";
    public string Text { get; set; } = "";
    public MessageType Type { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Conversation Conversation { get; set; } = null!;
    public AppUser Sender { get; set; } = null!;
}
