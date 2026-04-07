using TicketApp.Core.Application.Tickets;
using TicketApp.Core.Domain.Entities;

namespace TicketApp.Core.Application.Abstractions.Repositories;

public interface ITicketRepository
{
    Task<(IReadOnlyList<Ticket> Items, int TotalCount)> GetPagedAsync(TicketQuery query, CancellationToken cancellationToken = default);

    Task<Ticket?> GetByIdAsync(int id, bool includeComments = false, bool asNoTracking = true, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default);

    Task<bool> SoftDeleteAsync(int id, CancellationToken cancellationToken = default);
}
