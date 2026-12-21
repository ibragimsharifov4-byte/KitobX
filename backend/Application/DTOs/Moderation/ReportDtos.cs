using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;

public class CreateReportDto
{
    [MaxLength(500)]
    public string? ReporterId { get; set; }
    [Range(1, int.MaxValue)]
    public int BookListingId { get; set; }
    [EnumDataType(typeof(ReportReason))]
    public ReportReason Reason { get; set; }
    [MaxLength(500)]
    public string Comment { get; set; } = "";
    [EnumDataType(typeof(ModerationStatus))]
    public ModerationStatus Status { get; set; }
}

public class ReportDto : CreateReportDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ReportFilter
{
    [MaxLength(500)]
    public string? ReporterId { get; set; }
    [Range(1, int.MaxValue)]
    public int? BookListingId { get; set; }
    [EnumDataType(typeof(ReportReason))]
    public ReportReason? Reason { get; set; }
    [MaxLength(500)]
    public string? Comment { get; set; }
    [EnumDataType(typeof(ModerationStatus))]
    public ModerationStatus? Status { get; set; }
}
