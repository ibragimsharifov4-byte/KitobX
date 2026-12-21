using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;

public class CreateSaleTransactionDto
{
    [Range(1, int.MaxValue)]
    public int PurchaseRequestId { get; set; }
    [Range(typeof(decimal), "0", "999999999999")]
    public decimal Amount { get; set; }
    [EnumDataType(typeof(SaleStatus))]
    public SaleStatus Status { get; set; }
}

public class SaleTransactionDto : CreateSaleTransactionDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SaleTransactionFilter
{
    [Range(1, int.MaxValue)]
    public int? PurchaseRequestId { get; set; }
    [EnumDataType(typeof(SaleStatus))]
    public SaleStatus? Status { get; set; }
}
