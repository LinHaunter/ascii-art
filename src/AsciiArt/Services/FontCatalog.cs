using System.IO;
using AsciiArt.Figlet;
using AsciiArt.Models;

namespace AsciiArt.Services;

public static class FontCatalog
{
    public static IReadOnlyList<FontEntry> Load()
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "Fonts");

        return File.ReadAllLines(Path.Combine(folder, "catalog.txt"))
            .Where(line => line.Contains('|'))
            .Select(line => line.Split('|'))
            .Select(parts => new FontEntry(parts[0], FigletFont.Load(Path.Combine(folder, parts[1]))))
            .ToList();
    }
}
