# ASCII Art

A small Windows desktop app that turns any text into ASCII art. Type something, pick one of 31 fonts, and copy the result or save it as a `.txt` file. There is also a gallery of ready-made drawings you can copy with one click.

It is written in C# with WPF on .NET 10. The FIGlet font parser is hand-written, so the project has no NuGet dependencies at all.

![ASCII Art main window](docs/images/preview.png)

## What it does

- Renders your text live as you type, in every font at once, so you can compare them side by side
- Shows the selected font in a large preview and every font in the list on the right
- Handles several lines of text (each line is rendered on its own, with an empty line between them)
- Copies the result to the clipboard, or saves it as a UTF-8 text file
- Has a gallery of ASCII drawings with next/previous buttons and a copy button
- Uses a borderless dark window with its own title bar

## Example output

Typing `WrongWay` with the Standard font:

```
 __        __                        __        __
 \ \      / /_ __  ___   _ __    __ _\ \      / /__ _  _   _
  \ \ /\ / /| '__|/ _ \ | '_ \  / _` |\ \ /\ / // _` || | | |
   \ V  V / | |  | (_) || | | || (_| | \ V  V /| (_| || |_| |
    \_/\_/  |_|   \___/ |_| |_| \__, |  \_/\_/  \__,_| \__, |
                                |___/                  |___/
```

The same text with ANSI Shadow:

```
██╗    ██╗██████╗  ██████╗ ███╗   ██╗ ██████╗ ██╗    ██╗ █████╗ ██╗   ██╗
██║    ██║██╔══██╗██╔═══██╗████╗  ██║██╔════╝ ██║    ██║██╔══██╗╚██╗ ██╔╝
██║ █╗ ██║██████╔╝██║   ██║██╔██╗ ██║██║  ███╗██║ █╗ ██║███████║ ╚████╔╝
██║███╗██║██╔══██╗██║   ██║██║╚██╗██║██║   ██║██║███╗██║██╔══██║  ╚██╔╝
╚███╔███╔╝██║  ██║╚██████╔╝██║ ╚████║╚██████╔╝╚███╔███╔╝██║  ██║   ██║
 ╚══╝╚══╝ ╚═╝  ╚═╝ ╚═════╝ ╚═╝  ╚═══╝ ╚═════╝  ╚══╝╚══╝ ╚═╝  ╚═╝   ╚═╝
```

## Using the app

1. Type your text in the **Your text** box.
2. Click a card in the **Fonts** list. The large **Preview** area on the left shows that font.
3. Press **Copy** to put the art on your clipboard, or **Download .txt** to save it to a file.
4. Use the panel at the bottom left to browse the drawings. The numbered buttons jump to a drawing, the arrows go to the previous or next one (they wrap around), and **Copy** copies the drawing that is on screen.

Only the printable ASCII characters (letters, digits and common symbols) are drawn. Anything else you type is skipped.

If the art looks broken after you paste it somewhere, the place you pasted it into is probably using a proportional font. Switch it to a monospaced one such as Cascadia Mono or Consolas. The drawings in the gallery use Braille characters, so they need a font that supports them (Segoe UI Symbol does, and the app falls back to it automatically).

## Download

Everything is on the [Releases](../../releases) page:

- **AsciiArt-win-x64.zip**: the ready-to-run app. Extract it anywhere and open `AsciiArt.exe`. It carries the .NET runtime with it, so nothing has to be installed first. Keep the exe next to the `Fonts`, `Art` and `Assets` folders from the zip, because the app reads them at startup and shows an error and closes if they are missing.
- **Source code (zip)** and **Source code (tar.gz)**: the full project, added by GitHub to every release.

## Adding a font

1. Put the `.flf` file in `src/AsciiArt/Fonts`.
2. Add a line to `Fonts/catalog.txt` with the name shown in the app, a pipe, and the file name:

   ```
   My Font|my-font.flf
   ```

The order of the lines in `catalog.txt` is the order of the cards in the app, and the first one is selected when the app starts.

The loader reads the standard FIGlet format. It only reads the 95 printable ASCII characters and ignores the layout flags in the header, so a font that depends on special smushing rules can look slightly different from what the `figlet` command prints.

## Adding a drawing

Save the drawing as a UTF-8 text file in `src/AsciiArt/Art` and name it `art-NN.txt`, for example `art-04.txt`. The number in the file name is the number shown on the button in the gallery, and the drawings are sorted by it.

## Fonts

The 31 fonts come from the FIGlet collection and were made by many different authors. Each `.flf` file keeps its original header with the author's name and terms.

## Credits

Made by FrontEvill, Lin and Easy-d. Join the community on [Discord](https://discord.gg/Q5NMsXMZA9).

## License

The code is released under the [MIT License](LICENSE). The fonts keep their own licenses, see above.
