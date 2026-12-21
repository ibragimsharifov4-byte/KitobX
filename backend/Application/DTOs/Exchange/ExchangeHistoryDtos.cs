using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;

public class CreateExchangeHistoryDto
{
    [Range(1, int.MaxValue)]
    public int ExchangeRequestId { get; set; }
    [EnumDataType(typeof(ExchangeStatus))]
    public ExchangeStatus Status { get; set; }
}

public class ExchangeHistoryDto : CreateExchangeHistoryDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ExchangeHistoryFilter
{
    [Range(1, int.MaxValue)]
    public int? ExchangeRequestId { get; set; }
    [EnumDataType(typeof(ExchangeStatus))]
    public ExchangeStatus? Status { get; set; }
}
