using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateMessageAttachmentDto
{
    [Range(1, int.MaxValue)]
    public int MessageId { get; set; }
    [Required, MaxLength(2048)]
    public string FileUrl { get; set; } = "";
    [MaxLength(500)]
    public string FileName { get; set; } = "";
}

public class MessageAttachmentDto : CreateMessageAttachmentDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class MessageAttachmentFilter
{
    [Range(1, int.MaxValue)]
    public int? MessageId { get; set; }
    [MaxLength(2048)]
    public string? FileUrl { get; set; }
    [MaxLength(500)]
    public string? FileName { get; set; }
}
