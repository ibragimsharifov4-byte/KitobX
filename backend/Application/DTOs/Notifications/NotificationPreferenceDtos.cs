namespace Application.DTOs;

public class CreateNotificationPreferenceDto
{
    public string? UserId { get; set; }
    public bool EmailEnabled { get; set; }
    public bool PushEnabled { get; set; }
}

public class NotificationPreferenceDto : CreateNotificationPreferenceDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class NotificationPreferenceFilter
{
    public string? UserId { get; set; }
    public bool? EmailEnabled { get; set; }
    public bool? PushEnabled { get; set; }
}
