namespace Application.DTOs;

public class CreateAuthorDto
{
    public string FullName { get; set; } = "";
    public string Biography { get; set; } = "";
}

public class AuthorDto : CreateAuthorDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AuthorFilter
{
    public string? FullName { get; set; }
    public string? Biography { get; set; }
}
