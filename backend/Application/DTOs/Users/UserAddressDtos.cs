using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateUserAddressDto
{
    [MaxLength(500)]
    public string? UserId { get; set; }
    [MaxLength(80)]
    public string City { get; set; } = "";
    [MaxLength(500)]
    public string Street { get; set; } = "";
    [MaxLength(500)]
    public string House { get; set; } = "";
}

public class UserAddressDto : CreateUserAddressDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UserAddressFilter
{
    [MaxLength(500)]
    public string? UserId { get; set; }
    [MaxLength(80)]
    public string? City { get; set; }
    [MaxLength(500)]
    public string? Street { get; set; }
    [MaxLength(500)]
    public string? House { get; set; }
}
