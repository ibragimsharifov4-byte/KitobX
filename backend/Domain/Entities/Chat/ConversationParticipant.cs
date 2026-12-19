using Domain.Interfaces;

namespace Domain.Entities;

public class ConversationParticipant : IEntity
{
    public int Id { get; set; }
    public int ConversationId { get; set; }
    public string UserId { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Conversation Conversation { get; set; } = null!;
    public AppUser User { get; set; } = null!;
}
