namespace Domain.Entities;

public class PriceChange
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public decimal OldPrice { get; set; }
    public decimal NewPrice { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}

public class PriceOffer
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public string BuyerId { get; set; } = "";
    public string SenderId { get; set; } = "";
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddDays(1);
}

public class SavedSearch
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string? SellerId { get; set; }
    public string Term { get; set; } = "";
    public string City { get; set; } = "";
    public decimal? MaxPrice { get; set; }
    public bool Paused { get; set; }
}

public class ExchangeVote
{
    public int Id { get; set; }
    public string Cycle { get; set; } = "";
    public string UserId { get; set; } = "";
    public bool Accepted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
