using Microsoft.EntityFrameworkCore;
using TicketApp.Core.Domain.Entities;
using TicketApp.Core.Domain.Enums;

namespace TicketApp.Core.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(TicketAppDbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Tickets.IgnoreQueryFilters().AnyAsync(cancellationToken))
        {
            return;
        }

        var tickets = new List<Ticket>
        {
            new()
            {
                Title = "No se puede acceder al VPN",
                Description = "Usuarios del area financiera no pueden conectarse al VPN.",
                Status = TicketStatus.EnProgreso,
                Priority = TicketPriority.Alta,
                AssignedTo = "soporte.n1"
            },
            new()
            {
                Title = "Error en impresora de recepcion",
                Description = "La impresora muestra atasco de papel constante.",
                Status = TicketStatus.EnEspera,
                Priority = TicketPriority.Media,
                AssignedTo = "infraestructura"
            },
            new()
            {
                Title = "Solicitud de alta de usuario",
                Description = "Alta de cuenta para nuevo colaborador de RRHH.",
                Status = TicketStatus.Nuevo,
                Priority = TicketPriority.Baja
            }
        };

        tickets[0].Comments.Add(new TicketComment
        {
            Author = "admin.it",
            Content = "Se reinicio el servicio de autenticacion, sigue inestable."
        });

        tickets[0].Comments.Add(new TicketComment
        {
            Author = "soporte.n1",
            Content = "Se solicita revisar firewall perimetral."
        });

        tickets[1].Comments.Add(new TicketComment
        {
            Author = "infraestructura",
            Content = "Pendiente repuesto del rodillo de arrastre."
        });

        await context.Tickets.AddRangeAsync(tickets, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}
