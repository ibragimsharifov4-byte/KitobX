using System.ComponentModel.DataAnnotations;
using Domain.Enums;
namespace Application.DTOs;

public class CreatePromotionDto
{
    [Range(1, int.MaxValue)]
    public int BookListingId { get; set; }
    [Range(1, int.MaxValue)]
    public int PromotionPlanId { get; set; }
    [EnumDataType(typeof(PromotionStatus))]
    public PromotionStatus Status { get; set; }
}

public class PromotionDto : CreatePromotionDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PromotionFilter
{
    [Range(1, int.MaxValue)]
    public int? BookListingId { get; set; }
    [Range(1, int.MaxValue)]
    public int? PromotionPlanId { get; set; }
    [EnumDataType(typeof(PromotionStatus))]
    public PromotionStatus? Status { get; set; }
}
