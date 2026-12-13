using System.Windows;
using System.Windows.Controls;
using AsciiArt.Models;
using AsciiArt.Services;

namespace AsciiArt.Views;

public partial class GalleryPanel : UserControl
{
    public GalleryPanel()
    {
        InitializeComponent();

        var pieces = ArtLibrary.Load();
        Numbers.ItemsSource = pieces;
        Numbers.SelectedIndex = pieces.Count > 0 ? 0 : -1;
    }

    public event Action<string>? Notified;

    private ArtPiece? Selected => Numbers.SelectedItem as ArtPiece;

    private void PieceChanged(object sender, SelectionChangedEventArgs e)
    {
        ArtText.Text = Selected?.Text ?? "";
    }

    private void Step(int direction)
    {
        var count = Numbers.Items.Count;

        if (count > 0)
        {
            Numbers.SelectedIndex = (Numbers.SelectedIndex + direction + count) % count;
        }
    }

    private void Previous(object sender, RoutedEventArgs e) => Step(-1);

    private void Next(object sender, RoutedEventArgs e) => Step(1);

    private void CopyPiece(object sender, RoutedEventArgs e)
    {
        if (Selected is { } piece)
        {
            Notified?.Invoke(TextTransfer.Copy(piece.Text) ? "Copied" : "Copy failed");
        }
    }
}
