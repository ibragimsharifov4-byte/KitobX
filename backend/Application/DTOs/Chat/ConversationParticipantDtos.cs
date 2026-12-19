namespace Application.DTOs;

public class CreateConversationParticipantDto
{
    public int ConversationId { get; set; }
    public string UserId { get; set; } = "";
}

public class ConversationParticipantDto : CreateConversationParticipantDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ConversationParticipantFilter
{
    public int? ConversationId { get; set; }
    public string? UserId { get; set; }
}
