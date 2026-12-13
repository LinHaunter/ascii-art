using System.ComponentModel;
using AsciiArt.Figlet;

namespace AsciiArt.Models;

public class FontEntry : INotifyPropertyChanged
{
    private string preview = "";

    public FontEntry(string name, FigletFont font)
    {
        Name = name;
        Font = font;
    }

    public string Name { get; }

    public FigletFont Font { get; }

    public string Preview
    {
        get => preview;
        set
        {
            preview = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Preview)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
