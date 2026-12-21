using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateUserBanDto
{
    [MaxLength(500)]
    public string UserId { get; set; } = "";
    [MaxLength(500)]
    public string Reason { get; set; } = "";
    [Range(1, 36500)]
    public int Days { get; set; }
}

public class UserBanDto : CreateUserBanDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserBanFilter
{
    [MaxLength(500)]
    public string? UserId { get; set; }
    [MaxLength(500)]
    public string? Reason { get; set; }
}
