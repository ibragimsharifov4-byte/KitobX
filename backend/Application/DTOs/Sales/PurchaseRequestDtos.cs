using Domain.Enums;
namespace Application.DTOs;

public class CreatePurchaseRequestDto
{
    public int BookListingId { get; set; }
    public string? BuyerId { get; set; }
    public string Comment { get; set; } = "";
    public PurchaseStatus Status { get; set; }
}

public class PurchaseRequestDto : CreatePurchaseRequestDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PurchaseRequestFilter
{
    public int? BookListingId { get; set; }
    public string? BuyerId { get; set; }
    public string? Comment { get; set; }
    public PurchaseStatus? Status { get; set; }
}
