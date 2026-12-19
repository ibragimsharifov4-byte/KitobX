using Domain.Interfaces;

namespace Domain.Entities;

public class UserProfile : IEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string Bio { get; set; } = "";
    public string City { get; set; } = "";
    public string AvatarUrl { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public AppUser User { get; set; } = null!;
}
