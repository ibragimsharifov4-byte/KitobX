using Domain.Interfaces;

namespace Domain.Entities;

public class ExchangeOffer : IEntity
{
    public int Id { get; set; }
    public int ExchangeRequestId { get; set; }
    public int BookListingId { get; set; }
    public string Comment { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ExchangeRequest ExchangeRequest { get; set; } = null!;
    public BookListing BookListing { get; set; } = null!;
}
