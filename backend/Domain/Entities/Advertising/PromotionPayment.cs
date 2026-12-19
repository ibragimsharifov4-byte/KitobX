using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class PromotionPayment : IEntity
{
    public int Id { get; set; }
    public int PromotionId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Promotion Promotion { get; set; } = null!;
}
