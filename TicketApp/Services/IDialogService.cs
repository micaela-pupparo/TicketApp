namespace TicketApp.Services;

public interface IDialogService
{
    void OpenTicketDetail(int ticketId);

    void OpenCreateTicket();

    void OpenEditTicket(int ticketId);

    bool ConfirmDeleteTicket(string ticketTitle);
}
