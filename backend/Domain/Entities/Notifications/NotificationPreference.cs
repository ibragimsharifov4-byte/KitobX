using Domain.Interfaces;

namespace Domain.Entities;

public class NotificationPreference : IEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public bool EmailEnabled { get; set; }
    public bool PushEnabled { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public AppUser User { get; set; } = null!;
}
