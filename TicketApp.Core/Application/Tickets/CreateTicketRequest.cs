using TicketApp.Core.Domain.Enums;

namespace TicketApp.Core.Application.Tickets;

public sealed class CreateTicketRequest
{
    public string Title { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public TicketStatus Status { get; init; } = TicketStatus.Nuevo;

    public TicketPriority Priority { get; init; } = TicketPriority.Media;

    public string? AssignedTo { get; init; }
}
