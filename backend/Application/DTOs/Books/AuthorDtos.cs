using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateAuthorDto
{
    [Required, MaxLength(70)]
    public string FullName { get; set; } = "";
    [MaxLength(500)]
    public string Biography { get; set; } = "";
}

public class AuthorDto : CreateAuthorDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AuthorFilter
{
    [MaxLength(70)]
    public string? FullName { get; set; }
    [MaxLength(500)]
    public string? Biography { get; set; }
}
