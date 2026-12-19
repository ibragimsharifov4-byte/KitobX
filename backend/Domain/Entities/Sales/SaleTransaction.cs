using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class SaleTransaction : IEntity
{
    public int Id { get; set; }
    public int PurchaseRequestId { get; set; }
    public decimal Amount { get; set; }
    public SaleStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public PurchaseRequest PurchaseRequest { get; set; } = null!;
}
