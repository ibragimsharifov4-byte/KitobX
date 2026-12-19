using Domain.Enums;
namespace Application.DTOs;

public class CreateExchangeRequestDto
{
    public int BookListingId { get; set; }
    public string? RequesterId { get; set; }
    public string Comment { get; set; } = "";
    public ExchangeStatus Status { get; set; }
}

public class ExchangeRequestDto : CreateExchangeRequestDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ExchangeRequestFilter
{
    public int? BookListingId { get; set; }
    public string? RequesterId { get; set; }
    public string? Comment { get; set; }
    public ExchangeStatus? Status { get; set; }
}

public class ExchangeNoticeDto
{
    public int Id { get; set; }
    public int BookListingId { get; set; }
    public string Title { get; set; } = "";
    public string Person { get; set; } = "";
    public string Comment { get; set; } = "";
    public bool Incoming { get; set; }
    public ExchangeStatus Status { get; set; }
    public int? ConversationId { get; set; }
    public DateTime CreatedAt { get; set; }
}
