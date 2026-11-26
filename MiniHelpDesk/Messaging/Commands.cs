
using MiniHelpDesk.Models;

namespace MiniHelpDesk.Messaging;

public class AddTicketCommand
{
    public Ticket Ticket { get; set; }

    public AddTicketCommand(Ticket ticket)
    {
        Ticket = ticket;
    }
}

public class DeleteTicketCommand
{
    public int Id { get; set; }

    public DeleteTicketCommand(int id)
    {
        Id = id;
    }
}

public class ChangeStatusCommand
{
    public int Id { get; set; }
    public string Status { get; set; }

    public ChangeStatusCommand(int id, string status)
    {
        Id = id;
        Status = status;
    }
}
