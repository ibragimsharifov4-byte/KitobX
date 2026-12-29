namespace Domain.Entities;

public class Reservation
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public string BuyerId { get; set; } = "";
    public DateTime? ApprovedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public string? Reason { get; set; }
    public static bool Available(DateTime expiresAt, DateTime now) => expiresAt <= now;
}
