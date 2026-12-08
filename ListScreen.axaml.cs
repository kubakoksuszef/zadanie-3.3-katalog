using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Katalog;

public partial class ListScreen : UserControl
{
    private readonly MainWindow _window;
    private List<PositionEntry> _positions = new();

    public ListScreen()
    {
        InitializeComponent();
        _window = null!;
    }

    public ListScreen(MainWindow window)
    {
        InitializeComponent();
        _window = window;
        LoadPositions();
    }

    private void LoadPositions()
    {
        _positions = PositionStore.LoadPositions();
        RefreshList();
        StatusText.Text = $"Wczytano pozycji: {_positions.Count}.";
    }

    private void RefreshList()
    {
        var items = new List<string>();
        foreach (PositionEntry position in _positions)
        {
            items.Add($"{position.Title} ({position.Year}) — ocena: {position.Rating}");
        }

        PositionsList.ItemsSource = items;
    }

    private void OnDetailsClick(object? sender, RoutedEventArgs e)
    {
        int index = PositionsList.SelectedIndex;
        if (index < 0 || index >= _positions.Count)
        {
            StatusText.Text = "Wybierz pozycję z listy.";
            return;
        }

        _window.ShowDetails(_positions[index]);
    }

    private void OnAddClick(object? sender, RoutedEventArgs e)
    {
        _window.ShowAddForm();
    }

    private void OnCountClick(object? sender, RoutedEventArgs e)
    {
        var lines = File.ReadAllLines("dane/pozycje.txt");
        CountText.Text = $"Pozycji w pliku: {lines.Length}";
    }
}
