using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class Promotion : IEntity
{
    public int Id { get; set; }
    public int BookListingId { get; set; }
    public int PromotionPlanId { get; set; }
    public PromotionStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public BookListing BookListing { get; set; } = null!;
    public PromotionPlan PromotionPlan { get; set; } = null!;
}
