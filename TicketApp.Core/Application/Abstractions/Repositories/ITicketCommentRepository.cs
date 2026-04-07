using TicketApp.Core.Domain.Entities;

namespace TicketApp.Core.Application.Abstractions.Repositories;

public interface ITicketCommentRepository
{
    Task<IReadOnlyList<TicketComment>> GetByTicketIdAsync(int ticketId, CancellationToken cancellationToken = default);

    Task<TicketComment?> GetByIdAsync(int id, bool asNoTracking = true, CancellationToken cancellationToken = default);

    Task AddAsync(TicketComment comment, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(TicketComment comment, CancellationToken cancellationToken = default);

    Task<bool> SoftDeleteAsync(int id, CancellationToken cancellationToken = default);
}
