using Domain.Enums;
namespace Application.DTOs;

public class CreateSaleTransactionDto
{
    public int PurchaseRequestId { get; set; }
    public decimal Amount { get; set; }
    public SaleStatus Status { get; set; }
}

public class SaleTransactionDto : CreateSaleTransactionDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SaleTransactionFilter
{
    public int? PurchaseRequestId { get; set; }
    public SaleStatus? Status { get; set; }
}
