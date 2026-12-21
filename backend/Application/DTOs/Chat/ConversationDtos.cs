using System.ComponentModel.DataAnnotations;
namespace Application.DTOs;

public class CreateConversationDto
{
    [Required, MaxLength(250)]
    public string Title { get; set; } = "";
}

public class ConversationDto : CreateConversationDto
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ConversationFilter
{
    [MaxLength(250)]
    public string? Title { get; set; }
}
