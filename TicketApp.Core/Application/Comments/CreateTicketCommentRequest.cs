namespace TicketApp.Core.Application.Comments;

public sealed class CreateTicketCommentRequest
{
    public int TicketId { get; init; }

    public string Author { get; init; } = string.Empty;

    public string Content { get; init; } = string.Empty;
}
