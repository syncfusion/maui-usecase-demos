using MindMapMaker.Core.Models;

namespace MindMapMaker.Core.Services;

public readonly record struct LayoutPoint(double X, double Y);

public sealed record MindMapLayoutResult(
    IReadOnlyDictionary<string, LayoutPoint> Positions,
    IReadOnlyList<(string ParentId, string ChildId)> Links);

/// <summary>
/// Calculates a center position for every visible topic (Section 5). Main topics alternate sides,
/// children sit one column further out, and each parent is centred on its visible children.
/// The model is read only. SortOrder is never changed.
/// </summary>
public static class MindMapLayoutService
{
    public const double NodeWidth = 140;
    public const double NodeHeight = 50;

    public static MindMapLayoutResult Calculate(MindMapDocument document)
    {
        var positions = new Dictionary<string, LayoutPoint>();
        var links = new List<(string, string)>();
        var root = document.Root;
        positions[root.Id] = new LayoutPoint(0, 0);

        var mains = document.Children(root.Id).ToList();
        PlaceSide(document, mains.Where(t => t.Side == BranchSide.Left), -1, positions, links);
        PlaceSide(document, mains.Where(t => t.Side != BranchSide.Left), 1, positions, links);

        return new MindMapLayoutResult(positions, links);
    }

    private static void PlaceSide(
        MindMapDocument document,
        IEnumerable<MindMapTopic> mains,
        int sign,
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

        // Centre the whole side vertically around the central topic.
        var rowStep = NodeHeight + document.VerticalSpacing;
        var columnStep = NodeWidth + document.HorizontalSpacing;
        var centre = (nextRow - 1) / 2.0;
        foreach (var (id, (row, depth)) in rows)
        {
            positions[id] = new LayoutPoint(sign * depth * columnStep, (row - centre) * rowStep);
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
