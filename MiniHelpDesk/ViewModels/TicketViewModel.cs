
using System.Collections.ObjectModel;
using System.ComponentModel;
using MiniHelpDesk.Models;
using MiniHelpDesk.Data;
using MiniHelpDesk.Messaging;

/*************************************************************************
 * nazwa klasy:
 * TicketViewModel
 *
 * opis:
 * Klasa łączy dane zgłoszeń z interfejsem użytkownika.
 * Obsługuje dodawanie, usuwanie i zmianę statusu zgłoszeń.
 * Udostępnia liczbę wszystkich i aktywnych zgłoszeń.
 *
 * autor:
 * Kornel Tworek
 *************************************************************************/

namespace MiniHelpDesk.ViewModels;

public class TicketViewModel : INotifyPropertyChanged
{
    private ITicketRepository repository;
    private Handlers handlers;
    private CommandBus commandBus;

    public ObservableCollection<Ticket> Tickets { get; set; }
        = new ObservableCollection<Ticket>();

    public int TotalTickets
    {
        get { return Tickets.Count; }
    }

    public int ActiveTickets
    {
        get
        {
            return Tickets.Count(t =>
                t.Status != "Zamknięte" &&
                t.Status != "Zakończone");
        }
    }

    private Ticket? selectedTicket;

    public Ticket? SelectedTicket
    {
        get { return selectedTicket; }
        set
        {
            selectedTicket = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs("SelectedTicket"));
        }
    }

    private string title = "";

    public string Title
    {
        get { return title; }
        set
        {
            title = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs("Title"));
        }
    }

    private string description = "";

    public string Description
    {
        get { return description; }
        set
        {
            description = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs("Description"));
        }
    }

    private string priority = "";

    public string Priority
    {
        get { return priority; }
        set
        {
            priority = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs("Priority"));
        }
    }

    private string message = "";

    public string Message
    {
        get { return message; }
        set
        {
            message = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs("Message"));
        }
    }

    public RelayCommand AddCommand { get; set; }
    public RelayCommand DeleteCommand { get; set; }
    public RelayCommand ClearCommand { get; set; }

    public TicketViewModel()
    {
        repository = new InMemoryTicketRepository();
        handlers = new Handlers(repository);
        commandBus = new CommandBus(handlers);

        AddCommand = new RelayCommand(AddTicket);
        DeleteCommand = new RelayCommand(DeleteTicket);
        ClearCommand = new RelayCommand(ClearForm);

        RefreshTickets();
    }

    private void RefreshTickets()
    {
        List<Ticket> list = commandBus.Send(new GetAllTicketsQuery());

        for (int i = Tickets.Count - 1; i >= 0; i--)
        {
            bool exists = list.Any(t => t.Id == Tickets[i].Id);

            if (!exists)
                Tickets.RemoveAt(i);
        }

        foreach (Ticket ticket in list)
        {
            int index = -1;

            for (int i = 0; i < Tickets.Count; i++)
            {
                if (Tickets[i].Id == ticket.Id)
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                Tickets.Add(ticket);
            }
            else
            {
                Tickets[index] = ticket;
            }
        }

        PropertyChanged?.Invoke(this,
            new PropertyChangedEventArgs("TotalTickets"));

        PropertyChanged?.Invoke(this,
            new PropertyChangedEventArgs("ActiveTickets"));
    }

    private void AddTicket()
    {
        Ticket ticket = new Ticket();

        ticket.Title = Title;
        ticket.Description = Description;
        ticket.Priority = Priority;

        if (string.IsNullOrWhiteSpace(Priority))
        {
            Message = "Wybierz priorytet.";
            return;
        }

        string? error = TicketValidator.Validate(ticket);

        if (error != null)
        {
            Message = error;
            return;
        }

        commandBus.Send(new AddTicketCommand(ticket));

        Message = "Dodano zgłoszenie.";
        RefreshTickets();
        ClearForm();
    }

    private void DeleteTicket()
    {
        if (SelectedTicket == null)
        {
            Message = "Wybierz zgłoszenie do usunięcia.";
            return;
        }

        commandBus.Send(new DeleteTicketCommand(SelectedTicket.Id));

        Message = "Usunięto zgłoszenie.";
        RefreshTickets();
        ClearForm();
    }

    private void ClearForm()
    {
        Title = "";
        Description = "";
        Priority = "";
        SelectedTicket = null;
    }

    public void ChangeStatus(int id, string status)
    {
        commandBus.Send(new ChangeStatusCommand(id, status));

        RefreshTickets();
        Message = "Zmieniono status zgłoszenia.";
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
