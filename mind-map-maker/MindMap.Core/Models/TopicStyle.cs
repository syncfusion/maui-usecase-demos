namespace MindMapMaker.Core.Models;

/// <summary>Visual style of one topic. Immutable; replace it to change a style.</summary>
public sealed record TopicStyle(string FillColor, string TextColor, TopicShape Shape, int FontSize)
{
    /// <summary>Fixed palette for fill and text colors (FR-05).</summary>
    public static readonly IReadOnlyList<string> Palette =
    [
        "#1E63D6", "#2E7D32", "#C62828", "#EF6C00",
        "#6A1B9A", "#00838F", "#424242", "#FFFFFF",
    ];

    public static readonly IReadOnlyList<int> FontSizes = [12, 14, 16, 20, 24];

    public static TopicStyle ForLevel(int level) => level switch
    {
        0 => new TopicStyle("#1E63D6", "#FFFFFF", TopicShape.Ellipse, 20),
        1 => new TopicStyle("#D6E6FB", "#1F1F1F", TopicShape.RoundedRectangle, 16),
        _ => new TopicStyle("#F2F2F2", "#1F1F1F", TopicShape.Rectangle, 14),
    };
}
