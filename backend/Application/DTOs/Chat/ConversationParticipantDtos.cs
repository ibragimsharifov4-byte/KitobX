using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateConversationParticipantDto
{
    [Range(1, int.MaxValue)]
    public int ConversationId { get; set; }
    [MaxLength(500)]
    public string UserId { get; set; } = "";
}

public class ConversationParticipantDto : CreateConversationParticipantDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ConversationParticipantFilter
{
    [Range(1, int.MaxValue)]
    public int? ConversationId { get; set; }
    [MaxLength(500)]
    public string? UserId { get; set; }
}
