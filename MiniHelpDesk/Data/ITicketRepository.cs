
using MiniHelpDesk.Models;

/*************************************************************************
 * nazwa klasy:
 * ITicketRepository
 *
 * opis:
 * Interfejs określa operacje wykonywane na zgłoszeniach.
 *
 * metody:
 * GetAll, pobiera wszystkie zgłoszenia.
 * GetById, wyszukuje zgłoszenie po numerze.
 * Add, dodaje nowe zgłoszenie.
 * Delete, usuwa zgłoszenie.
 *
 * autor:
 * Kornel Tworek
 *************************************************************************/

namespace MiniHelpDesk.Data;

public interface ITicketRepository
{
    List<Ticket> GetAll();

    Ticket? GetById(int id);

    void Add(Ticket ticket);

    void Delete(int id);
}
