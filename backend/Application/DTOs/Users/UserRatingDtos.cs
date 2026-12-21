using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateUserRatingDto
{
    [MaxLength(500)]
    public string UserId { get; set; } = "";
    [MaxLength(500)]
    public string? RaterId { get; set; }
    [Range(1, 5)]
    public int Score { get; set; }
}

public class UserRatingDto : CreateUserRatingDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserRatingFilter
{
    [MaxLength(500)]
    public string? UserId { get; set; }
    [MaxLength(500)]
    public string? RaterId { get; set; }
}
