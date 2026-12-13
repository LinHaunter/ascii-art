using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using AsciiArt.Figlet;
using AsciiArt.Models;
using AsciiArt.Services;

namespace AsciiArt;

public partial class MainWindow : Window
{
    private const string DiscordUrl = "https://discord.gg/Q5NMsXMZA9";

    private readonly IReadOnlyList<FontEntry> fonts = FontCatalog.Load();
    private readonly DispatcherTimer statusTimer = new() { Interval = TimeSpan.FromSeconds(1.8) };

    public MainWindow()
    {
        InitializeComponent();

        statusTimer.Tick += (_, _) =>
        {
            StatusText.Text = "";
            statusTimer.Stop();
        };

        Gallery.Notified += Notify;
        FontList.ItemsSource = fonts;
        FontList.SelectedIndex = 0;
        RenderAll();
    }

    private FontEntry? Current => FontList.SelectedItem as FontEntry;

    private static string Compose(FigletFont font, string text)
    {
        var lines = text.Replace("\r", "").Split('\n');
        return string.Join("\n\n", lines.Select(line => string.IsNullOrWhiteSpace(line) ? "" : font.Render(line)));
    }

    private void RenderAll()
    {
        foreach (var entry in fonts)
        {
            entry.Preview = Compose(entry.Font, InputBox.Text);
        }

        OutputText.Text = Current?.Preview ?? "";
    }

    private void Notify(string message)
    {
        StatusText.Text = message;
        statusTimer.Stop();
        statusTimer.Start();
    }

    private void InputChanged(object sender, TextChangedEventArgs e)
    {
        if (IsInitialized)
        {
            RenderAll();
        }
    }

    private void FontPicked(object sender, SelectionChangedEventArgs e)
    {
        if (IsInitialized)
        {
            OutputText.Text = Current?.Preview ?? "";
        }
    }

    private void CopyOutput(object sender, RoutedEventArgs e)
    {
        Notify(TextTransfer.Copy(OutputText.Text) ? "Copied" : "Copy failed");
    }

    private void DownloadOutput(object sender, RoutedEventArgs e)
    {
        var path = TextTransfer.SaveAs(OutputText.Text, "ascii-art.txt");

        if (path is not null)
        {
            Notify("Saved " + Path.GetFileName(path));
        }
    }

    private void OpenDiscord(object sender, RoutedEventArgs e)
    {
        Process.Start(new ProcessStartInfo(DiscordUrl) { UseShellExecute = true });
    }
}
