using System.Collections.ObjectModel;
using TicketApp.Core.Application.Tickets;
using TicketApp.Core.Domain.Enums;
using TicketApp.Services;

namespace TicketApp.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private readonly ITicketService _ticketService;
    private readonly IDialogService _dialogService;
    private bool _isLoading;
    private string? _errorMessage;
    private TicketListItemDto? _selectedTicket;
    private string? _searchText;
    private TicketStatus? _selectedStatus;
    private DateTime? _fromDate;
    private DateTime? _toDate;

    public MainWindowViewModel(ITicketService ticketService, IDialogService dialogService)
    {
        _ticketService = ticketService;
        _dialogService = dialogService;

        RefreshCommand = new AsyncRelayCommand(RefreshAsync, () => !IsLoading);
        SearchCommand = new AsyncRelayCommand(LoadTicketsAsync, () => !IsLoading);
        OpenCreateTicketCommand = new AsyncRelayCommand(OpenCreateTicketAsync, () => !IsLoading);
        OpenTicketDetailCommand = new RelayCommand(OpenTicketDetail, CanOpenSelection);
        OpenEditTicketCommand = new AsyncRelayCommand(OpenEditTicketAsync, CanOpenSelection);
        DeleteTicketCommand = new AsyncRelayCommand(DeleteTicketAsync, CanOpenSelection);

        StatusOptions =
        [
            new StatusFilterItem("All", null),
            new StatusFilterItem("New", TicketStatus.Nuevo),
            new StatusFilterItem("In Progress", TicketStatus.EnProgreso),
            new StatusFilterItem("On Hold", TicketStatus.EnEspera),
            new StatusFilterItem("Closed", TicketStatus.Cerrado)
        ];
    }

    public ObservableCollection<TicketListItemDto> Tickets { get; } = [];

    public IReadOnlyList<StatusFilterItem> StatusOptions { get; }

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (SetProperty(ref _isLoading, value))
            {
                RefreshCommand.RaiseCanExecuteChanged();
                SearchCommand.RaiseCanExecuteChanged();
                OpenCreateTicketCommand.RaiseCanExecuteChanged();
                OpenEditTicketCommand.RaiseCanExecuteChanged();
                OpenTicketDetailCommand.RaiseCanExecuteChanged();
                DeleteTicketCommand.RaiseCanExecuteChanged();
                OnPropertyChanged(nameof(IsEmpty));
            }
        }
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public TicketListItemDto? SelectedTicket
    {
        get => _selectedTicket;
        set
        {
            if (SetProperty(ref _selectedTicket, value))
            {
                OpenEditTicketCommand.RaiseCanExecuteChanged();
                OpenTicketDetailCommand.RaiseCanExecuteChanged();
                DeleteTicketCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string? SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public TicketStatus? SelectedStatus
    {
        get => _selectedStatus;
        set => SetProperty(ref _selectedStatus, value);
    }

    public DateTime? FromDate
    {
        get => _fromDate;
        set => SetProperty(ref _fromDate, value);
    }

    public DateTime? ToDate
    {
        get => _toDate;
        set => SetProperty(ref _toDate, value);
    }

    public bool IsEmpty => !IsLoading && Tickets.Count == 0;

    public AsyncRelayCommand RefreshCommand { get; }

    public AsyncRelayCommand SearchCommand { get; }

    public AsyncRelayCommand OpenCreateTicketCommand { get; }

    public RelayCommand OpenTicketDetailCommand { get; }

    public AsyncRelayCommand OpenEditTicketCommand { get; }

    public AsyncRelayCommand DeleteTicketCommand { get; }

    public Task InitializeAsync()
    {
        return LoadTicketsAsync();
    }

    private async Task RefreshAsync()
    {
        SearchText = null;
        SelectedStatus = null;
        FromDate = null;
        ToDate = null;

        await LoadTicketsAsync();
    }

    private async Task LoadTicketsAsync()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var result = await _ticketService.GetPagedAsync(new TicketQuery
            {
                Text = string.IsNullOrWhiteSpace(SearchText) ? null : SearchText.Trim(),
                Status = SelectedStatus,
                FromDateUtc = FromDate?.Date,
                ToDateUtc = ToDate?.Date,
                Page = 1,
                PageSize = 100,
                SortBy = TicketSortBy.CreatedAtDesc
            });

            Tickets.Clear();
            foreach (var ticket in result.Items)
            {
                Tickets.Add(ticket);
            }

            OnPropertyChanged(nameof(IsEmpty));
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error loading tickets: {ex.Message}";
            OnPropertyChanged(nameof(IsEmpty));
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task OpenCreateTicketAsync()
    {
        _dialogService.OpenCreateTicket();
        await LoadTicketsAsync();
    }

    private void OpenTicketDetail(object? parameter)
    {
        var ticket = ResolveTicket(parameter);
        if (ticket is null)
        {
            return;
        }

        _dialogService.OpenTicketDetail(ticket.Id);
    }

    private async Task OpenEditTicketAsync(object? parameter)
    {
        var ticket = ResolveTicket(parameter);
        if (ticket is null)
        {
            return;
        }

        _dialogService.OpenEditTicket(ticket.Id);
        await LoadTicketsAsync();
    }

    private async Task DeleteTicketAsync(object? parameter)
    {
        var ticket = ResolveTicket(parameter);
        if (ticket is null)
        {
            return;
        }

        if (!_dialogService.ConfirmDeleteTicket(ticket.Title))
        {
            return;
        }

        try
        {
            IsLoading = true;
            ErrorMessage = null;

            var wasDeleted = await _ticketService.DeleteAsync(ticket.Id);
            if (!wasDeleted)
            {
                ErrorMessage = "The ticket could not be deleted because it no longer exists.";
                return;
            }

            if (SelectedTicket?.Id == ticket.Id)
            {
                SelectedTicket = null;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error deleting ticket: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }

        await LoadTicketsAsync();
    }

    private bool CanOpenSelection(object? parameter)
    {
        return !IsLoading && ResolveTicket(parameter) is not null;
    }

    private TicketListItemDto? ResolveTicket(object? parameter)
    {
        return parameter as TicketListItemDto ?? SelectedTicket;
    }
}

public sealed record StatusFilterItem(string Label, TicketStatus? Value);
