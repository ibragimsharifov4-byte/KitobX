using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class PurchaseRequest : IEntity
{
    public int Id { get; set; }
    public int BookListingId { get; set; }
    public string BuyerId { get; set; } = "";
    public string Comment { get; set; } = "";
    public PurchaseStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public BookListing BookListing { get; set; } = null!;
    public AppUser Buyer { get; set; } = null!;
}
