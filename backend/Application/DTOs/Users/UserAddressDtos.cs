namespace Application.DTOs;

public class CreateUserAddressDto
{
    public string? UserId { get; set; }
    public string City { get; set; } = "";
    public string Street { get; set; } = "";
    public string House { get; set; } = "";
}

public class UserAddressDto : CreateUserAddressDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserAddressFilter
{
    public string? UserId { get; set; }
    public string? City { get; set; }
    public string? Street { get; set; }
    public string? House { get; set; }
}
