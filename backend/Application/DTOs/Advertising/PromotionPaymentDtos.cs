using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;

public class CreatePromotionPaymentDto
{
    [Range(1, int.MaxValue)]
    public int PromotionId { get; set; }
    [Range(typeof(decimal), "0", "999999999999")]
    public decimal Amount { get; set; }
    [EnumDataType(typeof(PaymentMethod))]
    public PaymentMethod Method { get; set; }
    [EnumDataType(typeof(PaymentStatus))]
    public PaymentStatus Status { get; set; }
}

public class PromotionPaymentDto : CreatePromotionPaymentDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PromotionPaymentFilter
{
    [Range(1, int.MaxValue)]
    public int? PromotionId { get; set; }
    [EnumDataType(typeof(PaymentMethod))]
    public PaymentMethod? Method { get; set; }
    [EnumDataType(typeof(PaymentStatus))]
    public PaymentStatus? Status { get; set; }
}
