using System.Windows;

namespace AsciiArt;

public partial class App : Application
{
    public App()
    {
        DispatcherUnhandledException += (_, e) =>
        {
            var message = e.Exception.InnerException?.Message ?? e.Exception.Message;
            MessageBox.Show(message, "ASCII Art", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
            Shutdown(1);
        };
    }
}
