using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;

public class CreateMessageDto
{
    [Range(1, int.MaxValue)]
    public int ConversationId { get; set; }
    [MaxLength(500)]
    public string? SenderId { get; set; }
    [Required, MaxLength(4000)]
    public string Text { get; set; } = "";
    [EnumDataType(typeof(MessageType))]
    public MessageType Type { get; set; }
    public bool IsRead { get; set; }
}

public class MessageDto : CreateMessageDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class MessageFilter
{
    [Range(0, int.MaxValue)] public int? AfterId { get; set; }
    [Range(1, int.MaxValue)] public int? BeforeId { get; set; }
    [Range(1, int.MaxValue)]
    public int? ConversationId { get; set; }
    [MaxLength(500)]
    public string? SenderId { get; set; }
    [MaxLength(4000)]
    public string? Text { get; set; }
    [EnumDataType(typeof(MessageType))]
    public MessageType? Type { get; set; }
    public bool? IsRead { get; set; }
}
