namespace TicketApp.Core.Application.Comments;

public sealed class UpdateTicketCommentRequest
{
    public string Author { get; init; } = string.Empty;

    public string Content { get; init; } = string.Empty;
}
