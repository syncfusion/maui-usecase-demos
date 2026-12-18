using MindMapMaker.Models;

namespace MindMapMaker.Services;

public readonly record struct LayoutPoint(double X, double Y);

public sealed record MindMapLayoutResult(
    IReadOnlyDictionary<string, LayoutPoint> Positions,
    IReadOnlyList<(string ParentId, string ChildId)> Links);

/// <summary>
/// Calculates a center position for every visible topic (Section 5). Main topics alternate sides,
/// children sit one column further out, and each parent is centred on its visible children.
/// Orientation chooses the axis of growth; the layout style chooses the sides. The model is read only.
/// </summary>
public static class MindMapLayoutService
{
    public const double NodeWidth = 140;
    public const double NodeHeight = 50;
    public const double RootWidth = 150;
    public const double RootHeight = 75;

    public static MindMapLayoutResult Calculate(MindMapDocument document)
    {
        var positions = new Dictionary<string, LayoutPoint>();
        var links = new List<(string, string)>();
        var root = document.Root;
        positions[root.Id] = new LayoutPoint(0, 0);

        var vertical = document.Orientation == MapOrientation.Vertical;
        var scale = document.LayoutStyle == MapLayoutStyle.Compact ? 0.5 : 1;
        var horizontalGap = document.HorizontalSpacing * scale;
        var verticalGap = document.VerticalSpacing * scale;

        // Depth runs along the growth axis; rows run across it.
        var depthStep = vertical ? NodeHeight + verticalGap : NodeWidth + horizontalGap;
        var rowStep = vertical ? NodeWidth + horizontalGap : NodeHeight + verticalGap;

        var mains = document.Children(root.Id).ToList();
        PlaceSide(document, mains.Where(t => SideOf(document, t) == BranchSide.Left), -1, depthStep, rowStep, vertical, positions, links);
        PlaceSide(document, mains.Where(t => SideOf(document, t) != BranchSide.Left), 1, depthStep, rowStep, vertical, positions, links);

        return new MindMapLayoutResult(positions, links);
    }

    /// <summary>The side a main topic is drawn on. The Left and Right styles override the topic's own side.</summary>
    private static BranchSide SideOf(MindMapDocument document, MindMapTopic main) => document.LayoutStyle switch
    {
        MapLayoutStyle.Left => BranchSide.Left,
        MapLayoutStyle.Right => BranchSide.Right,
        _ => main.Side,
    };

    private static void PlaceSide(
        MindMapDocument document,
        IEnumerable<MindMapTopic> mains,
        int sign,
        double depthStep,
        double rowStep,
        bool vertical,
        Dictionary<string, LayoutPoint> positions,
        List<(string, string)> links)
    {
        var rows = new Dictionary<string, (double Row, int Depth)>();
        var nextRow = 0;
        foreach (var main in mains)
        {
            links.Add((document.RootId, main.Id));
            Place(document, main, 1, rows, ref nextRow, links);
        }

        // Centre the whole side around the central topic.
        var centre = (nextRow - 1) / 2.0;
        foreach (var (id, (row, depth)) in rows)
        {
            var depthOffset = sign * depth * depthStep;
            var rowOffset = (row - centre) * rowStep;
            positions[id] = vertical
                ? new LayoutPoint(rowOffset, depthOffset)
                : new LayoutPoint(depthOffset, rowOffset);
        }
    }

    private static double Place(
        MindMapDocument document,
        MindMapTopic topic,
        int depth,
        Dictionary<string, (double Row, int Depth)> rows,
        ref int nextRow,
        List<(string, string)> links)
    {
        var visibleChildren = topic.IsExpanded ? document.Children(topic.Id).ToList() : [];
        double row;
        if (visibleChildren.Count == 0)
        {
            row = nextRow++;
        }
        else
        {
            var first = 0.0;
            var last = 0.0;
            for (var i = 0; i < visibleChildren.Count; i++)
            {
                var child = visibleChildren[i];
                links.Add((topic.Id, child.Id));
                var childRow = Place(document, child, depth + 1, rows, ref nextRow, links);
                if (i == 0)
                {
                    first = childRow;
                }

                last = childRow;
            }

            row = (first + last) / 2.0;
        }

        rows[topic.Id] = (row, depth);
        return row;
    }
}
