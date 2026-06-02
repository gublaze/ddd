using Avalonia.Controls;

namespace name.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ExitButton.Click += (s, e) =>
        Close();
        GuestButton.Click+= (s, e) =>
        {
            var GuestWindow = new GuestWindow();
            GuestWindow.Show();
            Close();
        };
    }
}