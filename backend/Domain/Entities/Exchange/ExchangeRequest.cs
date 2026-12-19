using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class ExchangeRequest : IEntity
{
    public int Id { get; set; }
    public int BookListingId { get; set; }
    public string RequesterId { get; set; } = "";
    public string Comment { get; set; } = "";
    public ExchangeStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public BookListing BookListing { get; set; } = null!;
    public AppUser Requester { get; set; } = null!;
}
