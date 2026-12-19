using System.ComponentModel.DataAnnotations.Schema;
using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class BookListing : IEntity
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string UserId { get; set; } = "";
    public decimal Price { get; set; }
    public string District { get; set; } = "";
    public string City { get; set; } = "";
    public string Phone { get; set; } = "";
    public string WhatsApp { get; set; } = "";
    public int ViewsCount { get; set; }
    [NotMapped]
    public int LikesCount { get; set; }
    public BookCondition Condition { get; set; }
    public ListingType Type { get; set; }
    public ListingStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Book Book { get; set; } = null!;
    public AppUser User { get; set; } = null!;
}
