using Domain.Enums;
namespace Application.DTOs;

public class CreatePaymentDto
{
    public int SaleTransactionId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }
}

public class PaymentDto : CreatePaymentDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PaymentFilter
{
    public int? SaleTransactionId { get; set; }
    public PaymentMethod? Method { get; set; }
    public PaymentStatus? Status { get; set; }
}
