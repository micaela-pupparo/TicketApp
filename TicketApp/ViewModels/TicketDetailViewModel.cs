using TicketApp.Core.Application.Tickets;
using TicketApp.Core.Application.Comments;
using TicketApp.Services;

namespace TicketApp.ViewModels;

public sealed class TicketDetailViewModel : ViewModelBase, IDialogRequestClose
{
    private readonly ITicketService _ticketService;
    private readonly ITicketCommentService _ticketCommentService;
    private readonly IDialogService _dialogService;
    private bool _isLoading;
    private string? _errorMessage;
    private TicketDetailDto? _ticket;
    private string _newCommentText = string.Empty;

    public TicketDetailViewModel(
        ITicketService ticketService,
        ITicketCommentService ticketCommentService,
        IDialogService dialogService)
    {
        _ticketService = ticketService;
        _ticketCommentService = ticketCommentService;
        _dialogService = dialogService;

        AddCommentCommand = new AsyncRelayCommand(AddCommentAsync, CanAddComment);
        EditCommand = new AsyncRelayCommand(EditAsync, CanEdit);
        CloseTicketCommand = new AsyncRelayCommand(CloseTicketAsync, CanCloseTicket);
        CloseDialogCommand = new RelayCommand(() => RequestClose(false));
    }

    public event EventHandler<DialogCloseRequestedEventArgs>? CloseRequested;

    public TicketDetailDto? Ticket
    {
        get => _ticket;
        private set
        {
            if (SetProperty(ref _ticket, value))
            {
                AddCommentCommand.RaiseCanExecuteChanged();
                EditCommand.RaiseCanExecuteChanged();
                CloseTicketCommand.RaiseCanExecuteChanged();
                OnPropertyChanged(nameof(HasComments));
            }
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (SetProperty(ref _isLoading, value))
            {
                AddCommentCommand.RaiseCanExecuteChanged();
                EditCommand.RaiseCanExecuteChanged();
                CloseTicketCommand.RaiseCanExecuteChanged();
                OnPropertyChanged(nameof(HasComments));
            }
        }
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public string NewCommentText
    {
        get => _newCommentText;
        set
        {
            if (SetProperty(ref _newCommentText, value))
            {
                AddCommentCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool HasComments => !IsLoading && (Ticket?.Comments.Count ?? 0) > 0;

    public AsyncRelayCommand AddCommentCommand { get; }

    public AsyncRelayCommand EditCommand { get; }

    public AsyncRelayCommand CloseTicketCommand { get; }

    public RelayCommand CloseDialogCommand { get; }

    public async Task LoadAsync(int ticketId)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;

            Ticket = await _ticketService.GetByIdAsync(ticketId);
            if (Ticket is null)
            {
                ErrorMessage = "Ticket not found.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading ticket: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task AddCommentAsync()
    {
        if (Ticket is null)
        {
            return;
        }

        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var createdComment = await _ticketCommentService.CreateAsync(new CreateTicketCommentRequest
            {
                TicketId = Ticket.Id,
                Author = "User",
                Content = NewCommentText.Trim()
            });

            Ticket = new TicketDetailDto
            {
                Id = Ticket.Id,
                Title = Ticket.Title,
                Description = Ticket.Description,
                Status = Ticket.Status,
                Priority = Ticket.Priority,
                AssignedTo = Ticket.AssignedTo,
                CreatedAt = Ticket.CreatedAt,
                UpdatedAt = Ticket.UpdatedAt,
                Comments = Ticket.Comments
                    .Prepend(createdComment)
                    .ToList()
            };

            NewCommentText = string.Empty;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error adding comment: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task EditAsync()
    {
        if (!CanEdit())
        {
            return;
        }

        _dialogService.OpenEditTicket(Ticket!.Id);
        await LoadAsync(Ticket.Id);
    }

    private async Task CloseTicketAsync()
    {
        if (!CanCloseTicket())
        {
            return;
        }

        if (!_dialogService.ConfirmDeleteTicket(Ticket!.Title))
        {
            return;
        }

        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var wasClosed = await _ticketService.DeleteAsync(Ticket.Id);
            if (!wasClosed)
            {
                ErrorMessage = "The ticket could not be closed because it no longer exists.";
                return;
            }

            RequestClose(true);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error closing ticket: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private bool CanAddComment()
    {
        return !IsLoading
            && Ticket is not null
            && !string.IsNullOrWhiteSpace(NewCommentText);
    }

    private bool CanEdit()
    {
        return !IsLoading && Ticket is not null;
    }

    private bool CanCloseTicket()
    {
        return !IsLoading && Ticket is not null;
    }

    private void RequestClose(bool? dialogResult)
    {
        CloseRequested?.Invoke(this, new DialogCloseRequestedEventArgs(dialogResult));
    }
}
