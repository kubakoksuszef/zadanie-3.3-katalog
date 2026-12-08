using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Katalog;

public partial class AddScreen : UserControl
{
    private readonly MainWindow _window;

    public AddScreen()
    {
        InitializeComponent();
        _window = null!;
    }

    public AddScreen(MainWindow window)
    {
        InitializeComponent();
        _window = window;
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        string title = TitleBox.Text?.Trim() ?? string.Empty;
        string yearText = YearBox.Text?.Trim() ?? string.Empty;
        string ratingText = RatingBox.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title))
        {
            StatusText.Text = "Podaj tytuł.";
            return;
        }

        bool yearOk = int.TryParse(yearText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int year);
        if (!yearOk)
        {
            StatusText.Text = "Rok musi być liczbą całkowitą.";
            return;
        }

        bool ratingOk = int.TryParse(ratingText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int rating);
        if (!ratingOk)
        {
            StatusText.Text = "Ocena musi być liczbą całkowitą.";
            return;
        }

        try
        {
            List<PositionEntry> positions = PositionStore.LoadPositions();
            positions.Add(new PositionEntry(title, year, rating));
            PositionStore.SavePositions(positions);
            _window.ShowList();
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Nie udało się zapisać: {ex.Message}";
        }
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        _window.ShowList();
    }
}
