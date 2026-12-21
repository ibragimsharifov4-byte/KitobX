using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;

public class CreatePurchaseRequestDto
{
    [Range(1, int.MaxValue)]
    public int BookListingId { get; set; }
    [MaxLength(500)]
    public string? BuyerId { get; set; }
    [MaxLength(500)]
    public string Comment { get; set; } = "";
    [EnumDataType(typeof(PurchaseStatus))]
    public PurchaseStatus Status { get; set; }
}

public class PurchaseRequestDto : CreatePurchaseRequestDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PurchaseRequestFilter
{
    [Range(1, int.MaxValue)]
    public int? BookListingId { get; set; }
    [MaxLength(500)]
    public string? BuyerId { get; set; }
    [MaxLength(500)]
    public string? Comment { get; set; }
    [EnumDataType(typeof(PurchaseStatus))]
    public PurchaseStatus? Status { get; set; }
}
