using Godot;

namespace Shamanlands.Client.UserInterface;

/// <summary>Text overlay with the current level, the controls and error messages.</summary>
internal sealed class StatusOverlay
{
    private const int FontSize = 24;
    private const int OutlineSize = 8;
    private const float Margin = 24;

    private const string Controls =
        "1 bis 5: Zufallskarte     N / B: nächste / vorige     G: Größe     T: Stämme     M: Karten des Originals\n" +
        "Pfeile: bewegen und drehen, mit Strg seitlich     + / - oder Mausrad: Ansicht     Eingabe: Planet\n" +
        "Linksklick: auswählen oder losschicken     Ziehen: mehrere auswählen     Rechtsklick: Auswahl aufheben\n" +
        "Mausrand: schieben     Mittlere Maustaste: drehen     " +
        "O: Ordner des Originals     Esc: beenden";

    private const string MissingInstallation =
        "Populous: The Beginning ist nicht eingerichtet. O: den Ordner auswählen, in dem es liegt";

    private readonly Label _label;

    /// <summary>Adds the overlay to the window.</summary>
    public StatusOverlay(Window window)
    {
        _label = new Label { Position = new Vector2(Margin, Margin) };
        _label.AddThemeFontSizeOverride("font_size", FontSize);
        _label.AddThemeConstantOverride("outline_size", OutlineSize);
        _label.AddThemeColorOverride("font_outline_color", new Color(0, 0, 0, 0.7f));
        window.AddChild(_label);
    }

    /// <summary>Shows the title of a level and the controls.</summary>
    public void ShowLevel(string title, bool isGameInstalled)
    {
        string text = $"{title}\n{Controls}";
        if (!isGameInstalled)
        {
            text += $"\n{MissingInstallation}";
        }

        _label.Text = text;
    }

    /// <summary>Shows an error message.</summary>
    public void ShowError(string message)
    {
        _label.Text = $"{message}\n{Controls}";
    }
}
