using Godot;

namespace Shamanlands.View;

/// <summary>The text at the upper left of the screen.</summary>
internal sealed class Caption
{
    private const int FontSize = 24;
    private const int OutlineSize = 8;
    private const float Margin = 24;

    private readonly Label _label = new() { Position = new Vector2(Margin, Margin) };

    /// <summary>Puts itself into the window, still without a text.</summary>
    public Caption(Window window)
    {
        _label.AddThemeFontSizeOverride("font_size", FontSize);
        _label.AddThemeConstantOverride("outline_size", OutlineSize);
        _label.AddThemeColorOverride("font_outline_color", new Color(0, 0, 0, 0.7f));
        window.AddChild(_label);
    }

    /// <summary>Shows this text in place of the one before.</summary>
    public void Show(string text)
    {
        _label.Text = text;
    }
}
