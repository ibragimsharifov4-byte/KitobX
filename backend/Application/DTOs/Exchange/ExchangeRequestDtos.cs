using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;

public class CreateExchangeRequestDto
{
    public int BookListingId { get; set; }
    [MaxLength(500)]
    public string? RequesterId { get; set; }
    [MaxLength(500)]
    public string Comment { get; set; } = "";
    [EnumDataType(typeof(ExchangeStatus))]
    public ExchangeStatus Status { get; set; }
}

public class ExchangeRequestDto : CreateExchangeRequestDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ExchangeRequestFilter
{
    [Range(1, int.MaxValue)]
    public int? BookListingId { get; set; }
    [MaxLength(500)]
    public string? RequesterId { get; set; }
    [MaxLength(500)]
    public string? Comment { get; set; }
    [EnumDataType(typeof(ExchangeStatus))]
    public ExchangeStatus? Status { get; set; }
}

public class ExchangeNoticeDto
{
    public int Id { get; set; }
    public int BookListingId { get; set; }
    [Required, MaxLength(250)]
    public string Title { get; set; } = "";
    [MaxLength(500)]
    public string Person { get; set; } = "";
    [MaxLength(500)]
    public string Comment { get; set; } = "";
    public bool Incoming { get; set; }
    [EnumDataType(typeof(ExchangeStatus))]
    public ExchangeStatus Status { get; set; }
    [Range(1, int.MaxValue)]
    public int? ConversationId { get; set; }
    public DateTime CreatedAt { get; set; }
}
