using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class Payment : IEntity
{
    public int Id { get; set; }
    public int SaleTransactionId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public SaleTransaction SaleTransaction { get; set; } = null!;
}
