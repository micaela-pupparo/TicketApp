using TicketApp.Core.Domain.Enums;

namespace TicketApp.Core.Domain.Entities;

public sealed class Ticket : AuditableEntity
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public TicketStatus Status { get; set; } = TicketStatus.Nuevo;

    public TicketPriority Priority { get; set; } = TicketPriority.Media;

    public string? AssignedTo { get; set; }

    public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
}
