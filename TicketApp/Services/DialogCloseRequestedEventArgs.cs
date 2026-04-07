namespace TicketApp.Services;

public sealed class DialogCloseRequestedEventArgs : EventArgs
{
    public DialogCloseRequestedEventArgs(bool? dialogResult = null)
    {
        DialogResult = dialogResult;
    }

    public bool? DialogResult { get; }
}
