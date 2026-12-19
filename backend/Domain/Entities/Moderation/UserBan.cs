using Domain.Interfaces;

namespace Domain.Entities;

public class UserBan : IEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string Reason { get; set; } = "";
    public int Days { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public AppUser User { get; set; } = null!;
}
