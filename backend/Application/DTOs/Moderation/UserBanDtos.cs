namespace Application.DTOs;

public class CreateUserBanDto
{
    public string UserId { get; set; } = "";
    public string Reason { get; set; } = "";
    public int Days { get; set; }
}

public class UserBanDto : CreateUserBanDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserBanFilter
{
    public string? UserId { get; set; }
    public string? Reason { get; set; }
}
