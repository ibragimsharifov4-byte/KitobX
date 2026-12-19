using Domain.Enums;
namespace Application.DTOs;

public class CreateMessageDto
{
    public int ConversationId { get; set; }
    public string? SenderId { get; set; }
    public string Text { get; set; } = "";
    public MessageType Type { get; set; }
    public bool IsRead { get; set; }
}

public class MessageDto : CreateMessageDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class MessageFilter
{
    public int? ConversationId { get; set; }
    public string? SenderId { get; set; }
    public string? Text { get; set; }
    public MessageType? Type { get; set; }
    public bool? IsRead { get; set; }
}
