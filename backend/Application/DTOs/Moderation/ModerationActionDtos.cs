namespace Application.DTOs;

public class CreateModerationActionDto
{
    public int ReportId { get; set; }
    public string? AdminId { get; set; }
    public string Note { get; set; } = "";
}

public class ModerationActionDto : CreateModerationActionDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ModerationActionFilter
{
    public int? ReportId { get; set; }
    public string? AdminId { get; set; }
    public string? Note { get; set; }
}
