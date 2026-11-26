
using MiniHelpDesk.Data;
using MiniHelpDesk.Models;

/*************************************************************************
 * nazwa klasy:
 * Handlers
 *
 * opis:
 * Klasa obsługuje komendy i zapytania dotyczące zgłoszeń.
 * Korzysta z repozytorium, aby wykonywać operacje na danych.
 *
 * pola:
 * repository, ITicketRepository, repozytorium zgłoszeń
 *
 * autor:
 * Kornel Tworek
 *************************************************************************/

namespace MiniHelpDesk.Messaging;

public class Handlers
{
    private ITicketRepository repository;

    public Handlers(ITicketRepository repository)
    {
        this.repository = repository;
    }

    public void Add(AddTicketCommand command)
    {
        if (command == null || command.Ticket == null)
            return;

        repository.Add(command.Ticket);
    }

    public void Delete(DeleteTicketCommand command)
    {
        if (command == null)
            return;

        repository.Delete(command.Id);
    }

    public void ChangeStatus(ChangeStatusCommand command)
    {
        if (command == null)
            return;

        Ticket? ticket = repository.GetById(command.Id);

        if (ticket != null)
        {
            ticket.Status = command.Status;
        }
    }

    public List<Ticket> GetAll(GetAllTicketsQuery query)
    {
        return repository.GetAll();
    }

    public Ticket? GetById(GetTicketByIdQuery query)
    {
        return repository.GetById(query.Id);
    }
}
