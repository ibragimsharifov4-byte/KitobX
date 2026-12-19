using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class Report : IEntity
{
    public int Id { get; set; }
    public string ReporterId { get; set; } = "";
    public int BookListingId { get; set; }
    public ReportReason Reason { get; set; }
    public string Comment { get; set; } = "";
    public ModerationStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public AppUser Reporter { get; set; } = null!;
    public BookListing BookListing { get; set; } = null!;
}
