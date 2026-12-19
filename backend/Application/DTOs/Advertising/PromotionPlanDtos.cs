namespace Application.DTOs;

public class CreatePromotionPlanDto
{
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int DurationDays { get; set; }
}

public class PromotionPlanDto : CreatePromotionPlanDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PromotionPlanFilter
{
    public string? Name { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
}
