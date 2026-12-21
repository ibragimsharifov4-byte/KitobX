using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;

public class CreatePaymentDto
{
    [Range(1, int.MaxValue)]
    public int SaleTransactionId { get; set; }
    [Range(typeof(decimal), "0", "999999999999")]
    public decimal Amount { get; set; }
    [EnumDataType(typeof(PaymentMethod))]
    public PaymentMethod Method { get; set; }
    [EnumDataType(typeof(PaymentStatus))]
    public PaymentStatus Status { get; set; }
}

public class PaymentDto : CreatePaymentDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PaymentFilter
{
    [Range(1, int.MaxValue)]
    public int? SaleTransactionId { get; set; }
    [EnumDataType(typeof(PaymentMethod))]
    public PaymentMethod? Method { get; set; }
    [EnumDataType(typeof(PaymentStatus))]
    public PaymentStatus? Status { get; set; }
}
