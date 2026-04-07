using Microsoft.Extensions.Logging;
using TicketApp.Core.Application.Abstractions.Repositories;
using TicketApp.Core.Application.Comments;
using TicketApp.Core.Domain.Entities;

namespace TicketApp.Core.Application.Services;

internal sealed class TicketCommentService : ITicketCommentService
{
    private readonly ITicketCommentRepository _commentRepository;
    private readonly ITicketRepository _ticketRepository;
    private readonly ILogger<TicketCommentService> _logger;

    public TicketCommentService(
        ITicketCommentRepository commentRepository,
        ITicketRepository ticketRepository,
        ILogger<TicketCommentService> logger)
    {
        _commentRepository = commentRepository;
        _ticketRepository = ticketRepository;
        _logger = logger;
    }

    public async Task<IReadOnlyList<TicketCommentDto>> GetByTicketIdAsync(int ticketId, CancellationToken cancellationToken = default)
    {
        var comments = await _commentRepository.GetByTicketIdAsync(ticketId, cancellationToken);

        return comments
            .Select(c => new TicketCommentDto
            {
                Id = c.Id,
                TicketId = c.TicketId,
                Author = c.Author,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            })
            .ToList();
    }

    public async Task<TicketCommentDto> CreateAsync(CreateTicketCommentRequest request, CancellationToken cancellationToken = default)
    {
        ValidateCommentInput(request.Author, request.Content);

        var ticketExists = await _ticketRepository.ExistsAsync(request.TicketId, cancellationToken);
        if (!ticketExists)
        {
            throw new InvalidOperationException($"No existe un ticket activo con Id {request.TicketId}.");
        }

        var comment = new TicketComment
        {
            TicketId = request.TicketId,
            Author = request.Author.Trim(),
            Content = request.Content.Trim()
        };

        await _commentRepository.AddAsync(comment, cancellationToken);

        _logger.LogInformation("Comentario creado con Id {CommentId} para Ticket {TicketId}", comment.Id, request.TicketId);

        return new TicketCommentDto
        {
            Id = comment.Id,
            TicketId = comment.TicketId,
            Author = comment.Author,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
            UpdatedAt = comment.UpdatedAt
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateTicketCommentRequest request, CancellationToken cancellationToken = default)
    {
        ValidateCommentInput(request.Author, request.Content);

        var updated = await _commentRepository.UpdateAsync(new TicketComment
        {
            Id = id,
            Author = request.Author.Trim(),
            Content = request.Content.Trim()
        }, cancellationToken);

        if (updated)
        {
            _logger.LogInformation("Comentario actualizado con Id {CommentId}", id);
        }

        return updated;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await _commentRepository.SoftDeleteAsync(id, cancellationToken);

        if (deleted)
        {
            _logger.LogInformation("Comentario eliminado logicamente con Id {CommentId}", id);
        }

        return deleted;
    }

    private static void ValidateCommentInput(string author, string content)
    {
        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("El autor es obligatorio.", nameof(author));
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException("El contenido es obligatorio.", nameof(content));
        }
    }
}
