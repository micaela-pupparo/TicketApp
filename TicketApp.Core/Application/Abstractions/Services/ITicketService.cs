using TicketApp.Core.Application.Common;

namespace TicketApp.Core.Application.Tickets;

public interface ITicketService
{
    Task<PagedResult<TicketListItemDto>> GetPagedAsync(TicketQuery query, CancellationToken cancellationToken = default);

    Task<TicketDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<TicketDetailDto> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, UpdateTicketRequest request, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
