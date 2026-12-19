namespace Application.DTOs;

public class CreateExchangeOfferDto
{
    public int ExchangeRequestId { get; set; }
    public int BookListingId { get; set; }
    public string Comment { get; set; } = "";
}

public class ExchangeOfferDto : CreateExchangeOfferDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ExchangeOfferFilter
{
    public int? ExchangeRequestId { get; set; }
    public int? BookListingId { get; set; }
    public string? Comment { get; set; }
}
