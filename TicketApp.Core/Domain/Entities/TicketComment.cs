namespace TicketApp.Core.Domain.Entities;

public sealed class TicketComment : AuditableEntity
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public string Author { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public Ticket Ticket { get; set; } = null!;
}
