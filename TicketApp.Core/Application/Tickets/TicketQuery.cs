using TicketApp.Core.Domain.Enums;

namespace TicketApp.Core.Application.Tickets;

public sealed class TicketQuery
{
    private int _page = 1;
    private int _pageSize = 20;

    public TicketStatus? Status { get; init; }

    public DateTime? FromDateUtc { get; init; }

    public DateTime? ToDateUtc { get; init; }

    public string? Text { get; init; }

    public TicketSortBy SortBy { get; init; } = TicketSortBy.CreatedAtDesc;

    public int Page
    {
        get => _page;
        init => _page = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = value < 1 ? 20 : Math.Min(value, 200);
    }
}
