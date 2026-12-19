namespace Application.DTOs;

public class CreateMessageAttachmentDto
{
    public int MessageId { get; set; }
    public string FileUrl { get; set; } = "";
    public string FileName { get; set; } = "";
}

public class MessageAttachmentDto : CreateMessageAttachmentDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class MessageAttachmentFilter
{
    public int? MessageId { get; set; }
    public string? FileUrl { get; set; }
    public string? FileName { get; set; }
}
