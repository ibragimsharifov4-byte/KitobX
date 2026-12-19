using Domain.Interfaces;

namespace Domain.Entities;

public class UserAddress : IEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string City { get; set; } = "";
    public string Street { get; set; } = "";
    public string House { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public AppUser User { get; set; } = null!;
}
