using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using TicketApp.ViewModels;
using TicketApp.Views;

namespace TicketApp.Services;

public sealed class DialogService : IDialogService
{
    private readonly IServiceProvider _serviceProvider;

    public DialogService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void OpenTicketDetail(int ticketId)
    {
        var viewModel = _serviceProvider.GetRequiredService<TicketDetailViewModel>();
        var owner = Application.Current?.MainWindow;
        var window = new TicketDetailWindow
        {
            DataContext = viewModel,
            Owner = owner
        };

        SubscribeToClose(window, viewModel, useDialogResult: false);

        if (owner is not null)
        {
            void OwnerActivated(object? _, EventArgs __)
            {
                if (window.IsVisible)
                {
                    window.Close();
                }
            }

            owner.Activated += OwnerActivated;
            window.Closed += (_, _) => owner.Activated -= OwnerActivated;
        }

        _ = viewModel.LoadAsync(ticketId);
        window.Show();
    }

    public void OpenCreateTicket()
    {
        var viewModel = _serviceProvider.GetRequiredService<TicketFormViewModel>();
        viewModel.InitializeForCreate();

        var window = new TicketFormWindow
        {
            DataContext = viewModel,
            Owner = Application.Current?.MainWindow
        };

        SubscribeToClose(window, viewModel, useDialogResult: true);
        window.ShowDialog();
    }

    public void OpenEditTicket(int ticketId)
    {
        var viewModel = _serviceProvider.GetRequiredService<TicketFormViewModel>();
        var window = new TicketFormWindow
        {
            DataContext = viewModel,
            Owner = Application.Current?.MainWindow
        };

        SubscribeToClose(window, viewModel, useDialogResult: true);
        _ = viewModel.InitializeForEditAsync(ticketId);
        window.ShowDialog();
    }

    public bool ConfirmDeleteTicket(string ticketTitle)
    {
        var result = MessageBox.Show(
            $"Are you sure you want to delete \"{ticketTitle}\"?",
            "Delete Ticket",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No);

        return result == MessageBoxResult.Yes;
    }

    private static void SubscribeToClose(
        Window window,
        IDialogRequestClose closableViewModel,
        bool useDialogResult)
    {
        void Handler(object? _, DialogCloseRequestedEventArgs args)
        {
            closableViewModel.CloseRequested -= Handler;

            if (args.DialogResult.HasValue && useDialogResult)
            {
                window.DialogResult = args.DialogResult;
            }
            else
            {
                window.Close();
            }
        }

        closableViewModel.CloseRequested += Handler;
    }
}
