namespace Application.DTOs;

public class CreateUserRatingDto
{
    public string UserId { get; set; } = "";
    public string? RaterId { get; set; }
    public int Score { get; set; }
}

public class UserRatingDto : CreateUserRatingDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserRatingFilter
{
    public string? UserId { get; set; }
    public string? RaterId { get; set; }
}
