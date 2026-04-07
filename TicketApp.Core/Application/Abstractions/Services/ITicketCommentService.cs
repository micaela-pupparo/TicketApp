namespace TicketApp.Core.Application.Comments;

public interface ITicketCommentService
{
    Task<IReadOnlyList<TicketCommentDto>> GetByTicketIdAsync(int ticketId, CancellationToken cancellationToken = default);

    Task<TicketCommentDto> CreateAsync(CreateTicketCommentRequest request, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(int id, UpdateTicketCommentRequest request, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
