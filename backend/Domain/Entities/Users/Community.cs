using Domain.Enums;

namespace Domain.Entities;

public class Handover
{
    public int Id { get; set; }
    public int ListingId { get; set; }
    public int ConversationId { get; set; }
    public string OwnerId { get; set; } = "";
    public string ReaderId { get; set; } = "";
    public string Title { get; set; } = "";
    public ListingType Kind { get; set; }
    public ListingStatus PreviousStatus { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ConfirmedAt { get; set; }
}

public class Feedback
{
    public int Id { get; set; }
    public int HandoverId { get; set; }
    public Handover Handover { get; set; } = null!;
    public string AuthorId { get; set; } = "";
    public string RecipientId { get; set; } = "";
    public int Score { get; set; }
    public string Comment { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Wish
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string Title { get; set; } = "";
}
