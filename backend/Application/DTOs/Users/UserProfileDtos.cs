using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateUserProfileDto
{
    [MaxLength(500)]
    public string? UserId { get; set; }
    [MaxLength(500)]
    public string Bio { get; set; } = "";
    [MaxLength(80)]
    public string City { get; set; } = "";
    [MaxLength(2048)]
    public string AvatarUrl { get; set; } = "";
}

public class UserProfileDto : CreateUserProfileDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserProfileFilter
{
    [MaxLength(500)]
    public string? UserId { get; set; }
    [MaxLength(500)]
    public string? Bio { get; set; }
    [MaxLength(80)]
    public string? City { get; set; }
    [MaxLength(2048)]
    public string? AvatarUrl { get; set; }
}
