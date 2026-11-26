
using System.ComponentModel;

/*************************************************************************
 * nazwa klasy:
 * Ticket
 *
 * opis:
 * Klasa przechowuje informacje o zgłoszeniu.
 * Informuje program o zmianach danych za pomocą INotifyPropertyChanged.
 *
 * autor:
 * Kornel Tworek
 *************************************************************************/

namespace MiniHelpDesk.Models;

public class Ticket : INotifyPropertyChanged
{
    public int Id { get; set; }

    private string title = "";

    public string Title
    {
        get { return title; }
        set
        {
            if (title == value)
                return;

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
            if (description == value)
                return;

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
            if (priority == value)
                return;

            priority = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs("Priority"));
        }
    }

    private string status = "Nowe";

    public string Status
    {
        get { return status; }
        set
        {
            if (status == value)
                return;

            status = value;
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs("Status"));
        }
    }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public event PropertyChangedEventHandler? PropertyChanged;
}
