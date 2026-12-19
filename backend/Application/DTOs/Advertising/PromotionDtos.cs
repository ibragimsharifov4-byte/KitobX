using Domain.Enums;
namespace Application.DTOs;

public class CreatePromotionDto
{
    public int BookListingId { get; set; }
    public int PromotionPlanId { get; set; }
    public PromotionStatus Status { get; set; }
}

public class PromotionDto : CreatePromotionDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PromotionFilter
{
    public int? BookListingId { get; set; }
    public int? PromotionPlanId { get; set; }
    public PromotionStatus? Status { get; set; }
}
