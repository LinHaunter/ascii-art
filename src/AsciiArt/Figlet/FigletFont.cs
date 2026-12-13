using System.IO;

namespace AsciiArt.Figlet;

public sealed class FigletFont
{
    private readonly Dictionary<char, string[]> glyphs = new();
    private readonly char hardBlank;
    private readonly int height;

    private FigletFont(char hardBlank, int height)
    {
        this.hardBlank = hardBlank;
        this.height = height;
    }

    public static FigletFont Load(string path)
    {
        var lines = File.ReadAllLines(path);
        var header = lines[0].Split(' ');
        var font = new FigletFont(header[0][^1], int.Parse(header[1]));
        var position = 1 + int.Parse(header[5]);

        for (var code = 32; code < 127; code++)
        {
            font.glyphs[(char)code] = font.ReadGlyph(lines, ref position);
        }

        return font;
    }

    public string Render(string text)
    {
        var rows = new string[height];
        Array.Fill(rows, "");

        foreach (var letter in text)
        {
            if (glyphs.TryGetValue(letter, out var glyph))
            {
                Append(rows, glyph, letter == ' ');
            }
        }

        return string.Join("\n", rows.Select(row => row.Replace(hardBlank, ' ').TrimEnd()));
    }

    private string[] ReadGlyph(string[] lines, ref int position)
    {
        var glyph = new string[height];

        for (var row = 0; row < height; row++)
        {
            var line = lines[position++];
            glyph[row] = line.TrimEnd(line[^1]);
        }

        var width = glyph.Max(row => row.Length);
        return glyph.Select(row => row.PadRight(width)).ToArray();
    }

    private static void Append(string[] rows, string[] glyph, bool isSpace)
    {
        var overlap = 0;

        if (!isSpace && rows[0].Length > 0)
        {
            overlap = Enumerable.Range(0, rows.Length)
                .Min(i => TrailingSpaces(rows[i]) + LeadingSpaces(glyph[i]));
        }

        for (var i = 0; i < rows.Length; i++)
        {
            var cut = Math.Min(overlap, TrailingSpaces(rows[i]));
            rows[i] = rows[i][..^cut] + glyph[i][(overlap - cut)..];
        }
    }

    private static int TrailingSpaces(string text) => text.Length - text.TrimEnd(' ').Length;

    private static int LeadingSpaces(string text) => text.Length - text.TrimStart(' ').Length;
}
