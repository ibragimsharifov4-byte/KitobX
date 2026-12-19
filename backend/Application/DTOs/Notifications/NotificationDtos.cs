using Domain.Enums;
namespace Application.DTOs;

public class CreateNotificationDto
{
    public string? UserId { get; set; }
    public string Text { get; set; } = "";
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
}

public class NotificationDto : CreateNotificationDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class NotificationFilter
{
    public string? UserId { get; set; }
    public string? Text { get; set; }
    public NotificationType? Type { get; set; }
    public bool? IsRead { get; set; }
}
