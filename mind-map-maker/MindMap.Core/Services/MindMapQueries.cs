using MindMapMaker.Core.Models;

namespace MindMapMaker.Core.Services;

/// <summary>Read-only views of a map: the text outline (FR-15) and search (FR-16).</summary>
public static class MindMapQueries
{
    /// <summary>Visible topics in tree order with their depth. Collapsed children are left out.</summary>
    public static IReadOnlyList<(MindMapTopic Topic, int Depth)> Outline(MindMapDocument document)
    {
        var rows = new List<(MindMapTopic, int)>();
        AddOutline(document, document.Root, 0, rows);
        return rows;
    }

    /// <summary>Topics whose title or description contains the query. Blank queries match nothing.</summary>
    public static IReadOnlyList<MindMapTopic> Search(MindMapDocument document, string? query)
    {
        var text = query?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            return [];
        }

        return document.Topics
            .Where(t => t.Title.Contains(text, StringComparison.OrdinalIgnoreCase)
                || t.Description.Contains(text, StringComparison.OrdinalIgnoreCase))
            .OrderBy(t => document.LevelOf(t))
            .ThenBy(t => t.SortOrder)
            .ToList();
    }

    private static void AddOutline(MindMapDocument document, MindMapTopic topic, int depth, List<(MindMapTopic, int)> rows)
    {
        rows.Add((topic, depth));
        if (!topic.IsExpanded)
        {
            return;
        }

        foreach (var child in document.Children(topic.Id))
        {
            AddOutline(document, child, depth + 1, rows);
        }
    }
}
