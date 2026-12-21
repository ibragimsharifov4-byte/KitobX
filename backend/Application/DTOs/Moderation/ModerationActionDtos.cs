using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateModerationActionDto
{
    [Range(1, int.MaxValue)]
    public int ReportId { get; set; }
    [MaxLength(500)]
    public string? AdminId { get; set; }
    [MaxLength(500)]
    public string Note { get; set; } = "";
}

public class ModerationActionDto : CreateModerationActionDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ModerationActionFilter
{
    [Range(1, int.MaxValue)]
    public int? ReportId { get; set; }
    [MaxLength(500)]
    public string? AdminId { get; set; }
    [MaxLength(500)]
    public string? Note { get; set; }
}
