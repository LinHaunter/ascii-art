using System.IO;
using AsciiArt.Models;

namespace AsciiArt.Services;

public static class ArtLibrary
{
    public static IReadOnlyList<ArtPiece> Load()
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "Art");

        return Directory.GetFiles(folder, "art-*.txt")
            .Select(path => new ArtPiece(
                int.Parse(Path.GetFileNameWithoutExtension(path)[4..]),
                File.ReadAllText(path)))
            .OrderBy(piece => piece.Number)
            .ToList();
    }
}
