/*************************************************************************
 * nazwa klasy:
 * App
 *
 * opis:
 * Klasa jest główną klasą aplikacji.
 * Ustawia ekran, który pojawi się po uruchomieniu programu.
 *
 * pola / właściwości:
 * Brak własnych pól i właściwości.
 *
 * autor:
 * Miłosz Szczypior
 *************************************************************************/

namespace MiniHelpDesk;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new MainPage());
    }
}
