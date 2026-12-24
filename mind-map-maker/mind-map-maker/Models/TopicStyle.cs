namespace MindMapMaker.Models;

/// <summary>Visual style of one hierarchy level. Immutable; replace it to change a style.</summary>
public sealed record TopicStyle(string FillColor, string TextColor, TopicShape Shape, int FontSize)
{
    public string StrokeColor { get; init; } = "#75BDF1";

    public StrokePattern StrokePattern { get; init; } = StrokePattern.Solid;

    public double StrokeThickness { get; init; } = 1;

    /// <summary>Node opacity from 0 to 1.</summary>
    public double Opacity { get; init; } = 1;

    /// <summary>Text opacity from 0 to 1. Independent of <see cref="Opacity"/>.</summary>
    public double TextOpacity { get; init; } = 1;

    public string FontFamily { get; init; } = "Arial";

    public bool IsBold { get; init; }

    public bool IsItalic { get; init; }

    public bool IsUnderline { get; init; }

    public static readonly IReadOnlyList<int> FontSizes = [12, 14, 16, 20, 24];

    public static TopicStyle ForLevel(int level) => level switch
    {
        0 => new TopicStyle("#D0ECFF", "#000000", TopicShape.Ellipse, 12) { StrokeColor = "#80BFEA" },
        1 => new TopicStyle("#D3EBFC", "#000000", TopicShape.RoundedRectangle, 16),
        _ => new TopicStyle("#F2F2F2", "#000000", TopicShape.Rectangle, 14),
    };
}
