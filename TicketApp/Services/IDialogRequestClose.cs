namespace TicketApp.Services;

public interface IDialogRequestClose
{
    event EventHandler<DialogCloseRequestedEventArgs>? CloseRequested;
}
