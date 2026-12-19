using Domain.Enums;
namespace Application.DTOs;

public class CreateReportDto
{
    public string? ReporterId { get; set; }
    public int BookListingId { get; set; }
    public ReportReason Reason { get; set; }
    public string Comment { get; set; } = "";
    public ModerationStatus Status { get; set; }
}

public class ReportDto : CreateReportDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ReportFilter
{
    public string? ReporterId { get; set; }
    public int? BookListingId { get; set; }
    public ReportReason? Reason { get; set; }
    public string? Comment { get; set; }
    public ModerationStatus? Status { get; set; }
}
