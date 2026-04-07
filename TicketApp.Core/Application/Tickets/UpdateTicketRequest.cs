using TicketApp.Core.Domain.Enums;

namespace TicketApp.Core.Application.Tickets;

public sealed class UpdateTicketRequest
{
    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public TicketStatus Status { get; init; }

    public TicketPriority Priority { get; init; }

    public string? AssignedTo { get; init; }
}
