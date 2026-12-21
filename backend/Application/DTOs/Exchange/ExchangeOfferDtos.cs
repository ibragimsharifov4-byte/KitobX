using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateExchangeOfferDto
{
    [Range(1, int.MaxValue)]
    public int ExchangeRequestId { get; set; }
    [Range(1, int.MaxValue)]
    public int BookListingId { get; set; }
    [MaxLength(500)]
    public string Comment { get; set; } = "";
}

public class ExchangeOfferDto : CreateExchangeOfferDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ExchangeOfferFilter
{
    [Range(1, int.MaxValue)]
    public int? ExchangeRequestId { get; set; }
    [Range(1, int.MaxValue)]
    public int? BookListingId { get; set; }
    [MaxLength(500)]
    public string? Comment { get; set; }
}
