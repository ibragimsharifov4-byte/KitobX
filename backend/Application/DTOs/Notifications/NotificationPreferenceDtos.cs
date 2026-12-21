using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateNotificationPreferenceDto
{
    [MaxLength(500)]
    public string? UserId { get; set; }
    public bool EmailEnabled { get; set; }
    public bool PushEnabled { get; set; }
}

public class NotificationPreferenceDto : CreateNotificationPreferenceDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class NotificationPreferenceFilter
{
    [MaxLength(500)]
    public string? UserId { get; set; }
    public bool? EmailEnabled { get; set; }
    public bool? PushEnabled { get; set; }
}
