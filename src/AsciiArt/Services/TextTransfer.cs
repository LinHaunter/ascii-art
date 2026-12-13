using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using Microsoft.Win32;

namespace AsciiArt.Services;

public static class TextTransfer
{
    public static bool Copy(string text)
    {
        try
        {
            Clipboard.SetText(text);
            return true;
        }
        catch (ExternalException)
        {
            return false;
        }
    }

    public static string? SaveAs(string text, string fileName)
    {
        var dialog = new SaveFileDialog
        {
            FileName = fileName,
            Filter = "Text file (*.txt)|*.txt"
        };

        if (dialog.ShowDialog() != true)
        {
            return null;
        }

        File.WriteAllText(dialog.FileName, text, new UTF8Encoding(true));
        return dialog.FileName;
    }
}
