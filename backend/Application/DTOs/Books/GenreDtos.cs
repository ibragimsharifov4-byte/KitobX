namespace Application.DTOs;

public class CreateGenreDto
{
    public string Name { get; set; } = "";
}

public class GenreDto : CreateGenreDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class GenreFilter
{
    public string? Name { get; set; }
}
