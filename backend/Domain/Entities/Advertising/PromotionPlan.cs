using Domain.Interfaces;

namespace Domain.Entities;

public class PromotionPlan : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int DurationDays { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
