
using System.Windows.Input;

/*************************************************************************
 * nazwa klasy:
 * RelayCommand
 *
 * opis:
 * Klasa pozwala wykonywać metody po kliknięciu przycisku
 * w interfejsie aplikacji.
 *
 * pole:
 * execute, Action, metoda wykonywana po kliknięciu
 *
 * autor:
 * Kornel Tworek
 *************************************************************************/

namespace MiniHelpDesk.ViewModels;

public class RelayCommand : ICommand
{
    private Action execute;

    public RelayCommand(Action execute)
    {
        this.execute = execute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        return true;
    }

    public void Execute(object? parameter)
    {
        execute();
    }
}
