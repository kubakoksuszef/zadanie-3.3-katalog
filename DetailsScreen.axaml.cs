using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Katalog;

public partial class DetailsScreen : UserControl
{
    private readonly MainWindow _window;

    public DetailsScreen()
    {
        InitializeComponent();
        _window = null!;
    }

    public DetailsScreen(MainWindow window, PositionEntry entry)
    {
        InitializeComponent();
        _window = window;
        ShowEntry(entry);
    }

    private void ShowEntry(PositionEntry entry)
    {
        TitleText.Text = $"Tytuł: {entry.Title}";
        YearText.Text = $"Rok: {entry.Year}";
        RatingText.Text = $"Ocena: {entry.Rating}";
    }

    private void OnBackClick(object? sender, RoutedEventArgs e)
    {
        _window.ShowList();
    }
}
