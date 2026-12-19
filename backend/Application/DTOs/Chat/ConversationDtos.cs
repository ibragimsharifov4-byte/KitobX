namespace Application.DTOs;

public class CreateConversationDto
{
    public string Title { get; set; } = "";
}

public class ConversationDto : CreateConversationDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ConversationFilter
{
    public string? Title { get; set; }
}
