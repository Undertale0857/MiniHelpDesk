
using MiniHelpDesk.Models;
using MiniHelpDesk.ViewModels;

/*************************************************************************
 * nazwa klasy:
 * MainPage
 *
 * opis:
 * Klasa obsługuje główny ekran aplikacji Mini HelpDesk.
 * Odpowiada za przyciski, formularz i wyświetlanie zgłoszeń.
 * Dopasowuje układ aplikacji do szerokości ekranu.
 *
 * autor:
 * Kornel Tworek
 *************************************************************************/

namespace MiniHelpDesk;

public partial class MainPage : ContentPage
{
    private TicketViewModel viewModel;

    private bool? isMobileLayout = null;

    public MainPage()
    {
        InitializeComponent();

        viewModel = new TicketViewModel();
        BindingContext = viewModel;

        TicketsList.ItemsSource = viewModel.Tickets;

        MainLayout.SizeChanged += MainLayout_SizeChanged;
    }

    private void MainLayout_SizeChanged(object? sender, EventArgs e)
    {
        double screenWidth = MainLayout.Width;

        if (screenWidth <= 0)
            return;

        if (screenWidth < 700)
        {
            if (isMobileLayout == true)
                return;

            isMobileLayout = true;

            MainLayout.ColumnDefinitions.Clear();
            MainLayout.RowDefinitions.Clear();

            MainLayout.ColumnDefinitions.Add(
                new ColumnDefinition(GridLength.Star));

            MainLayout.RowDefinitions.Add(
                new RowDefinition(GridLength.Auto));

            MainLayout.RowDefinitions.Add(
                new RowDefinition(GridLength.Star));

            Grid.SetRow(FormScroll, 0);
            Grid.SetColumn(FormScroll, 0);

            Grid.SetRow(ListLayout, 1);
            Grid.SetColumn(ListLayout, 0);
        }
        else
        {
            if (isMobileLayout == false)
                return;

            isMobileLayout = false;

            MainLayout.RowDefinitions.Clear();
            MainLayout.ColumnDefinitions.Clear();

            MainLayout.RowDefinitions.Add(
                new RowDefinition(GridLength.Star));

            MainLayout.ColumnDefinitions.Add(
                new ColumnDefinition(
                    new GridLength(0.9, GridUnitType.Star)));

            MainLayout.ColumnDefinitions.Add(
                new ColumnDefinition(
                    new GridLength(1.1, GridUnitType.Star)));

            Grid.SetRow(FormScroll, 0);
            Grid.SetColumn(FormScroll, 0);

            Grid.SetRow(ListLayout, 0);
            Grid.SetColumn(ListLayout, 1);
        }
    }

    private void AddClicked(object sender, EventArgs e)
    {
        ReadForm();
        viewModel.AddCommand.Execute(null);
        ShowMessage();
    }

    private void ClearClicked(object sender, EventArgs e)
    {
        viewModel.ClearCommand.Execute(null);
        ClearInputs();
        ShowMessage();
        TicketsList.SelectedItem = null;
    }

    private void DeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button button &&
            button.CommandParameter is int id)
        {
            Ticket? ticket = viewModel.Tickets.FirstOrDefault(t => t.Id == id);

            if (ticket != null)
                viewModel.SelectedTicket = ticket;

            viewModel.DeleteCommand.Execute(null);

            TicketsList.SelectedItem = null;
            ShowMessage();
        }
    }

    private void TicketSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Ticket ticket)
        {
            viewModel.SelectedTicket = ticket;
            ShowMessage();
        }
    }

    private void NewStatusClicked(object sender, EventArgs e)
    {
        ChangeStatus(sender, "Nowe");
    }

    private void ProgressStatusClicked(object sender, EventArgs e)
    {
        ChangeStatus(sender, "W trakcie");
    }

    private void DoneStatusClicked(object sender, EventArgs e)
    {
        ChangeStatus(sender, "Zamknięte");
    }

    private void ChangeStatus(object sender, string status)
    {
        if (sender is Button button &&
            button.CommandParameter is int id)
        {
            viewModel.ChangeStatus(id, status);
            ShowMessage();
        }
    }

    private void ReadForm()
    {
        viewModel.Title = TitleEntry.Text ?? "";
        viewModel.Description = DescriptionEditor.Text ?? "";
        viewModel.Priority = PriorityPicker.SelectedItem?.ToString() ?? "";
    }

    private void ClearInputs()
    {
        TitleEntry.Text = "";
        DescriptionEditor.Text = "";
        PriorityPicker.SelectedIndex = -1;
        TicketsList.SelectedItem = null;
    }

    private void ShowMessage()
    {
        MessageLabel.Text = viewModel.Message;
    }
}
