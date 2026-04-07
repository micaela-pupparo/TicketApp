using TicketApp.Core.Application.Comments;
using TicketApp.Core.Domain.Enums;

namespace TicketApp.Core.Application.Tickets;

public sealed class TicketDetailDto
{
    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public TicketStatus Status { get; init; }

    public TicketPriority Priority { get; init; }

    public string? AssignedTo { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime? UpdatedAt { get; init; }

    public IReadOnlyList<TicketCommentDto> Comments { get; init; } = [];
}
