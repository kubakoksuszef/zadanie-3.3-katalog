using Avalonia.Controls;

namespace Katalog;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ShowList();
    }

    public void ShowList()
    {
        MainContent.Content = new ListScreen(this);
    }

    public void ShowDetails(PositionEntry entry)
    {
        MainContent.Content = new DetailsScreen(this, entry);
    }

    public void ShowAddForm()
    {
        MainContent.Content = new AddScreen(this);
    }
}
