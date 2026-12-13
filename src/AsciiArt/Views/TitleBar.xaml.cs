using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace AsciiArt.Views;

public partial class TitleBar : UserControl
{
    public TitleBar()
    {
        InitializeComponent();
    }

    private void IconLoaded(object sender, RoutedEventArgs e)
    {
        Icon.Source = new Uri(Path.Combine(AppContext.BaseDirectory, "Assets", "icon.gif"));
        Icon.Play();
    }

    private void IconEnded(object sender, RoutedEventArgs e)
    {
        Icon.Position = TimeSpan.Zero;
        Icon.Play();
    }

    private void Minimize(object sender, RoutedEventArgs e) => SystemCommands.MinimizeWindow(Window.GetWindow(this));

    private void CloseWindow(object sender, RoutedEventArgs e) => SystemCommands.CloseWindow(Window.GetWindow(this));
}
