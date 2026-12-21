using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;

public class CreateNotificationDto
{
    [MaxLength(500)]
    public string? UserId { get; set; }
    [Required, MaxLength(4000)]
    public string Text { get; set; } = "";
    [EnumDataType(typeof(NotificationType))]
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
}

public class NotificationDto : CreateNotificationDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class NotificationFilter
{
    [MaxLength(500)]
    public string? UserId { get; set; }
    [MaxLength(4000)]
    public string? Text { get; set; }
    [EnumDataType(typeof(NotificationType))]
    public NotificationType? Type { get; set; }
    public bool? IsRead { get; set; }
}
