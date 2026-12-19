using Domain.Interfaces;

namespace Domain.Entities;

public class UserRating : IEntity
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string RaterId { get; set; } = "";
    public int Score { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public AppUser User { get; set; } = null!;
    public AppUser Rater { get; set; } = null!;
}
