using Microsoft.EntityFrameworkCore;
using TicketApp.Core.Application.Abstractions.Repositories;
using TicketApp.Core.Application.Tickets;
using TicketApp.Core.Domain.Entities;

namespace TicketApp.Core.Persistence.Repositories;

internal sealed class TicketRepository : ITicketRepository
{
    private readonly TicketAppDbContext _context;

    public TicketRepository(TicketAppDbContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<Ticket> Items, int TotalCount)> GetPagedAsync(TicketQuery query, CancellationToken cancellationToken = default)
    {
        var source = _context.Tickets
            .AsNoTracking()
            .AsQueryable();

        source = ApplyFilters(source, query);
        source = ApplySorting(source, query.SortBy);

        var totalCount = await source.CountAsync(cancellationToken);

        var items = await source
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<Ticket?> GetByIdAsync(int id, bool includeComments = false, bool asNoTracking = true, CancellationToken cancellationToken = default)
    {
        IQueryable<Ticket> source = _context.Tickets;

        if (asNoTracking)
        {
            source = source.AsNoTracking();
        }

        if (includeComments)
        {
            source = source.Include(t => t.Comments);
        }

        return await source.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.Tickets.AnyAsync(t => t.Id == id, cancellationToken);
    }

    public async Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        await _context.Tickets.AddAsync(ticket, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == ticket.Id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        existing.Title = ticket.Title;
        existing.Description = ticket.Description;
        existing.Status = ticket.Status;
        existing.Priority = ticket.Priority;
        existing.AssignedTo = ticket.AssignedTo;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> SoftDeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Tickets.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        existing.IsDeleted = true;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static IQueryable<Ticket> ApplyFilters(IQueryable<Ticket> source, TicketQuery query)
    {
        source = source.Where(t => !t.IsDeleted);

        if (query.Status.HasValue)
        {
            source = source.Where(t => t.Status == query.Status.Value);
        }

        if (query.FromDateUtc.HasValue)
        {
            source = source.Where(t => t.CreatedAt >= query.FromDateUtc.Value);
        }

        if (query.ToDateUtc.HasValue)
        {
            var toDateExclusive = query.ToDateUtc.Value.Date.AddDays(1);
            source = source.Where(t => t.CreatedAt < toDateExclusive);
        }

        if (!string.IsNullOrWhiteSpace(query.Text))
        {
            var text = query.Text.Trim();
            source = source.Where(t => t.Title.Contains(text) || t.Description.Contains(text));
        }

        return source;
    }

    private static IQueryable<Ticket> ApplySorting(IQueryable<Ticket> source, TicketSortBy sortBy)
    {
        return sortBy switch
        {
            TicketSortBy.CreatedAtAsc => source.OrderBy(t => t.CreatedAt),
            TicketSortBy.PriorityDesc => source.OrderByDescending(t => t.Priority).ThenByDescending(t => t.CreatedAt),
            TicketSortBy.PriorityAsc => source.OrderBy(t => t.Priority).ThenByDescending(t => t.CreatedAt),
            TicketSortBy.StatusDesc => source.OrderByDescending(t => t.Status).ThenByDescending(t => t.CreatedAt),
            TicketSortBy.StatusAsc => source.OrderBy(t => t.Status).ThenByDescending(t => t.CreatedAt),
            _ => source.OrderByDescending(t => t.CreatedAt)
        };
    }
}
