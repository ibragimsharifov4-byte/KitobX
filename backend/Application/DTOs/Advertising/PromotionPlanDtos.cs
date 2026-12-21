using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreatePromotionPlanDto
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = "";
    [Range(typeof(decimal), "0", "999999999999")]
    public decimal Price { get; set; }
    [Range(1, 36500)]
    public int DurationDays { get; set; }
}

public class PromotionPlanDto : CreatePromotionPlanDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PromotionPlanFilter
{
    [MaxLength(150)]
    public string? Name { get; set; }
    [Range(typeof(decimal), "0", "999999999999")]
    public decimal? MinPrice { get; set; }
    [Range(typeof(decimal), "0", "999999999999")]
    public decimal? MaxPrice { get; set; }
}
