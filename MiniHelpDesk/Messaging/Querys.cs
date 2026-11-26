
/*************************************************************************
 * nazwa klasy:
 * GetAllTicketsQuery
 *
 * opis:
 * Klasa oznacza zapytanie o pobranie wszystkich zgłoszeń.
 *
 * pola / właściwości:
 * Brak
 *
 * autor:
 * Kornel Tworek
 *************************************************************************/

namespace MiniHelpDesk.Messaging;

public class GetAllTicketsQuery
{
}

/*************************************************************************
 * nazwa klasy:
 * GetTicketByIdQuery
 *
 * opis:
 * Klasa przechowuje numer zgłoszenia, które chcemy znaleźć.
 *
 * właściwość:
 * Id, int, numer szukanego zgłoszenia
 *
 * autor:
 * Kornel Tworek
 *************************************************************************/

public class GetTicketByIdQuery
{
    public int Id { get; set; }

    public GetTicketByIdQuery(int id)
    {
        Id = id;
    }
}
