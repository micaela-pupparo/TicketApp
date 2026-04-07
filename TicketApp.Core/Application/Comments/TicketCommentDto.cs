namespace TicketApp.Core.Application.Comments;

public sealed class TicketCommentDto
{
    public int Id { get; init; }

    public int TicketId { get; init; }

    public string Author { get; init; } = string.Empty;

    public string Content { get; init; } = string.Empty;

    public DateTime CreatedAt { get; init; }

    public DateTime? UpdatedAt { get; init; }
}
