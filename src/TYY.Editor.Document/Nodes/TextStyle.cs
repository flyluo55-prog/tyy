namespace TYY.Editor.Document.Nodes;

public sealed class TextStyle
{
    public bool Bold { get; set; }

    public bool Italic { get; set; }

    public bool Underline { get; set; }

    public string? FontFamily { get; set; }

    /// <summary>Font size in points (pt).</summary>
    public double? FontSizePt { get; set; }

    /// <summary>CSS-compatible color value, e.g. #222222.</summary>
    public string? Color { get; set; }
}
