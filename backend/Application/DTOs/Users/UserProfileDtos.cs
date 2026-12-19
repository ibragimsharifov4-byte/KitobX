namespace Application.DTOs;

public class CreateUserProfileDto
{
    public string? UserId { get; set; }
    public string Bio { get; set; } = "";
    public string City { get; set; } = "";
    public string AvatarUrl { get; set; } = "";
}

public class UserProfileDto : CreateUserProfileDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserProfileFilter
{
    public string? UserId { get; set; }
    public string? Bio { get; set; }
    public string? City { get; set; }
    public string? AvatarUrl { get; set; }
}
