
using MiniHelpDesk.Models;

/*************************************************************************
 * nazwa klasy:
 * InMemoryTicketRepository
 *
 * opis:
 * Klasa przechowuje zgłoszenia w pamięci programu.
 * Umożliwia dodawanie, pobieranie i usuwanie zgłoszeń.
 * Każde nowe zgłoszenie otrzymuje kolejny numer.
 *
 * pola:
 * tickets, List<Ticket>, lista przechowująca zgłoszenia
 * nextId, int, numer następnego zgłoszenia
 *
 * autor:
 * Kornel Tworek
 *************************************************************************/

namespace MiniHelpDesk.Data;

public class InMemoryTicketRepository : ITicketRepository
{
    private List<Ticket> tickets = new List<Ticket>();

    private int nextId = 1;

    public List<Ticket> GetAll()
    {
        return new List<Ticket>(tickets);
    }

    public Ticket? GetById(int id)
    {
        return tickets.FirstOrDefault(t => t.Id == id);
    }

    public void Add(Ticket ticket)
    {
        ticket.Id = nextId;
        nextId++;

        tickets.Add(ticket);
    }

    public void Delete(int id)
    {
        Ticket? ticket = GetById(id);

        if (ticket != null)
        {
            tickets.Remove(ticket);
        }
    }
}
