using TicketApp.Core.Application.Tickets;
using TicketApp.Core.Domain.Enums;
using TicketApp.Services;

namespace TicketApp.ViewModels;

public sealed class TicketFormViewModel : ViewModelBase, IDialogRequestClose
{
    private readonly ITicketService _ticketService;
    private bool _isLoading;
    private string? _errorMessage;
    private int? _ticketId;
    private TicketFormMode _mode;
    private string _title = string.Empty;
    private string _description = string.Empty;
    private TicketStatus _status = TicketStatus.Nuevo;
    private TicketPriority _priority = TicketPriority.Media;
    private string? _assignedTo;

    public TicketFormViewModel(ITicketService ticketService)
    {
        _ticketService = ticketService;

        SaveCommand = new AsyncRelayCommand(SaveAsync, CanSave);
        CancelCommand = new RelayCommand(() => RequestClose(false));

        AvailableStatuses = Enum.GetValues<TicketStatus>();
        AvailablePriorities = Enum.GetValues<TicketPriority>();
    }

    public event EventHandler<DialogCloseRequestedEventArgs>? CloseRequested;

    public IEnumerable<TicketStatus> AvailableStatuses { get; }

    public IEnumerable<TicketPriority> AvailablePriorities { get; }

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (SetProperty(ref _isLoading, value))
            {
                SaveCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public string FormTitle => Mode == TicketFormMode.Create ? "Create Ticket" : "Edit Ticket";

    public TicketFormMode Mode
    {
        get => _mode;
        private set
        {
            if (SetProperty(ref _mode, value))
            {
                OnPropertyChanged(nameof(FormTitle));
            }
        }
    }

    public string Title
    {
        get => _title;
        set
        {
            if (SetProperty(ref _title, value))
            {
                SaveCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (SetProperty(ref _description, value))
            {
                SaveCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public TicketStatus Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public TicketPriority Priority
    {
        get => _priority;
        set => SetProperty(ref _priority, value);
    }

    public string? AssignedTo
    {
        get => _assignedTo;
        set => SetProperty(ref _assignedTo, value);
    }

    public AsyncRelayCommand SaveCommand { get; }

    public RelayCommand CancelCommand { get; }

    public void InitializeForCreate()
    {
        _ticketId = null;
        Mode = TicketFormMode.Create;
        ErrorMessage = null;

        Title = string.Empty;
        Description = string.Empty;
        Status = TicketStatus.Nuevo;
        Priority = TicketPriority.Media;
        AssignedTo = null;
    }

    public async Task InitializeForEditAsync(int ticketId)
    {
        _ticketId = ticketId;
        Mode = TicketFormMode.Edit;

        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var ticket = await _ticketService.GetByIdAsync(ticketId);
            if (ticket is null)
            {
                ErrorMessage = "Ticket not found.";
                return;
            }

            Title = ticket.Title;
            Description = ticket.Description;
            Status = ticket.Status;
            Priority = ticket.Priority;
            AssignedTo = ticket.AssignedTo;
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

    private async Task SaveAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;

            if (Mode == TicketFormMode.Create)
            {
                await _ticketService.CreateAsync(new CreateTicketRequest
                {
                    Title = Title,
                    Description = Description,
                    Status = Status,
                    Priority = Priority,
                    AssignedTo = AssignedTo
                });
            }
            else
            {
                if (!_ticketId.HasValue)
                {
                    ErrorMessage = "Ticket id is required for edit mode.";
                    return;
                }

                var updated = await _ticketService.UpdateAsync(_ticketId.Value, new UpdateTicketRequest
                {
                    Title = Title,
                    Description = Description,
                    Status = Status,
                    Priority = Priority,
                    AssignedTo = AssignedTo
                });

                if (!updated)
                {
                    ErrorMessage = "Ticket could not be updated.";
                    return;
                }
            }

            RequestClose(true);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error saving ticket: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private bool CanSave()
    {
        return !IsLoading
            && !string.IsNullOrWhiteSpace(Title)
            && !string.IsNullOrWhiteSpace(Description);
    }

    private void RequestClose(bool? dialogResult)
    {
        CloseRequested?.Invoke(this, new DialogCloseRequestedEventArgs(dialogResult));
    }
}
