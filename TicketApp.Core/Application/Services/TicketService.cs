using Microsoft.Extensions.Logging;
using TicketApp.Core.Application.Abstractions.Repositories;
using TicketApp.Core.Application.Common;
using TicketApp.Core.Application.Comments;
using TicketApp.Core.Application.Tickets;
using TicketApp.Core.Domain.Entities;

namespace TicketApp.Core.Application.Services;

internal sealed class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly ILogger<TicketService> _logger;

    public TicketService(ITicketRepository ticketRepository, ILogger<TicketService> logger)
    {
        _ticketRepository = ticketRepository;
        _logger = logger;
    }

    public async Task<PagedResult<TicketListItemDto>> GetPagedAsync(TicketQuery query, CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _ticketRepository.GetPagedAsync(query, cancellationToken);

        return new PagedResult<TicketListItemDto>
        {
            Items = items.Select(t => new TicketListItemDto
            {
                Id = t.Id,
                Title = t.Title,
                Status = t.Status,
                Priority = t.Priority,
                AssignedTo = t.AssignedTo,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
                CommentCount = t.Comments.Count(c => !c.IsDeleted)
            }).ToList(),
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<TicketDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id, includeComments: true, asNoTracking: true, cancellationToken);

        if (ticket is null)
        {
            return null;
        }

        return ToDetailDto(ticket);
    }

    public async Task<TicketDetailDto> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken = default)
    {
        ValidateTicketInput(request.Title, request.Description);

        var ticket = new Ticket
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Status = request.Status,
            Priority = request.Priority,
            AssignedTo = NormalizeOptional(request.AssignedTo)
        };

        await _ticketRepository.AddAsync(ticket, cancellationToken);

        _logger.LogInformation("Ticket creado con Id {TicketId}", ticket.Id);

        return await GetByIdAsync(ticket.Id, cancellationToken)
            ?? throw new InvalidOperationException("No fue posible recuperar el ticket recien creado.");
    }

    public async Task<bool> UpdateAsync(int id, UpdateTicketRequest request, CancellationToken cancellationToken = default)
    {
        ValidateTicketInput(request.Title, request.Description);

        var updated = await _ticketRepository.UpdateAsync(new Ticket
        {
            Id = id,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Status = request.Status,
            Priority = request.Priority,
            AssignedTo = NormalizeOptional(request.AssignedTo)
        }, cancellationToken);

        if (updated)
        {
            _logger.LogInformation("Ticket actualizado con Id {TicketId}", id);
        }

        return updated;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await _ticketRepository.SoftDeleteAsync(id, cancellationToken);

        if (deleted)
        {
            _logger.LogInformation("Ticket eliminado logicamente con Id {TicketId}", id);
        }

        return deleted;
    }

    private static TicketDetailDto ToDetailDto(Ticket ticket)
    {
        return new TicketDetailDto
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Status = ticket.Status,
            Priority = ticket.Priority,
            AssignedTo = ticket.AssignedTo,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt,
            Comments = ticket.Comments
                .Where(c => !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new TicketCommentDto
                {
                    Id = c.Id,
                    TicketId = c.TicketId,
                    Author = c.Author,
                    Content = c.Content,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt
                })
                .ToList()
        };
    }

    private static void ValidateTicketInput(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("El titulo es obligatorio.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("La descripcion es obligatoria.", nameof(description));
        }
    }

    private static string? NormalizeOptional(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value.Trim();
    }
}
