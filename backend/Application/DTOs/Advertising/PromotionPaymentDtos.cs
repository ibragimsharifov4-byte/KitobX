using Domain.Enums;
namespace Application.DTOs;

public class CreatePromotionPaymentDto
{
    public int PromotionId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public PaymentStatus Status { get; set; }
}

public class PromotionPaymentDto : CreatePromotionPaymentDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PromotionPaymentFilter
{
    public int? PromotionId { get; set; }
    public PaymentMethod? Method { get; set; }
    public PaymentStatus? Status { get; set; }
}
