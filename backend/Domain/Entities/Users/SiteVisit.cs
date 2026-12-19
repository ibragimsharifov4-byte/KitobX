namespace Domain.Entities;

public class SiteVisit
{
    public DateOnly Day { get; set; }
    public Guid Visitor { get; set; }
    public string? UserId { get; set; }
}
