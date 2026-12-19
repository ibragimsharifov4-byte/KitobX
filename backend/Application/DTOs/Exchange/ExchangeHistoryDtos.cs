using Domain.Enums;
namespace Application.DTOs;

public class CreateExchangeHistoryDto
{
    public int ExchangeRequestId { get; set; }
    public ExchangeStatus Status { get; set; }
}

public class ExchangeHistoryDto : CreateExchangeHistoryDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ExchangeHistoryFilter
{
    public int? ExchangeRequestId { get; set; }
    public ExchangeStatus? Status { get; set; }
}
