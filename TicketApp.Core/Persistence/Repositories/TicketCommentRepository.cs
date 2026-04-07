using Microsoft.EntityFrameworkCore;
using TicketApp.Core.Application.Abstractions.Repositories;
using TicketApp.Core.Domain.Entities;

namespace TicketApp.Core.Persistence.Repositories;

internal sealed class TicketCommentRepository : ITicketCommentRepository
{
    private readonly TicketAppDbContext _context;

    public TicketCommentRepository(TicketAppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TicketComment>> GetByTicketIdAsync(int ticketId, CancellationToken cancellationToken = default)
    {
        return await _context.TicketComments
            .AsNoTracking()
            .Where(c => c.TicketId == ticketId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<TicketComment?> GetByIdAsync(int id, bool asNoTracking = true, CancellationToken cancellationToken = default)
    {
        IQueryable<TicketComment> source = _context.TicketComments;

        if (asNoTracking)
        {
            source = source.AsNoTracking();
        }

        return await source.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task AddAsync(TicketComment comment, CancellationToken cancellationToken = default)
    {
        await _context.TicketComments.AddAsync(comment, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> UpdateAsync(TicketComment comment, CancellationToken cancellationToken = default)
    {
        var existing = await _context.TicketComments.FirstOrDefaultAsync(c => c.Id == comment.Id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        existing.Author = comment.Author;
        existing.Content = comment.Content;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> SoftDeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _context.TicketComments.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

        existing.IsDeleted = true;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
