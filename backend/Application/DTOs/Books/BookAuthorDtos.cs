using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateBookAuthorDto
{
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }
    [Range(1, int.MaxValue)]
    public int AuthorId { get; set; }
}

public class BookAuthorDto : CreateBookAuthorDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class BookAuthorFilter
{
    [Range(1, int.MaxValue)]
    public int? BookId { get; set; }
    [Range(1, int.MaxValue)]
    public int? AuthorId { get; set; }
}
