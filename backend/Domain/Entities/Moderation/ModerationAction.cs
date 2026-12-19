using Domain.Interfaces;

namespace Domain.Entities;

public class ModerationAction : IEntity
{
    public int Id { get; set; }
    public int ReportId { get; set; }
    public string AdminId { get; set; } = "";
    public string Note { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Report Report { get; set; } = null!;
    public AppUser Admin { get; set; } = null!;
}
