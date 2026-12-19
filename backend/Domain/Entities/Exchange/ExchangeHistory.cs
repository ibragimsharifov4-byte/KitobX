using Domain.Enums;
using Domain.Interfaces;

namespace Domain.Entities;

public class ExchangeHistory : IEntity
{
    public int Id { get; set; }
    public int ExchangeRequestId { get; set; }
    public ExchangeStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ExchangeRequest ExchangeRequest { get; set; } = null!;
}
