using MindMapMaker.Services;

namespace MindMapMaker.Models;

/// <summary>One map in the session: its topics, layout settings, zoom and undo history.</summary>
public sealed class MindMapDocument
{
    public const double MinZoom = 0.25;
    public const double MaxZoom = 3.0;

    private readonly List<MindMapTopic> _topics = [];

    public MindMapDocument(string name, string centralTitle)
    {
        Name = RequireText(name, "Map name");
        var root = new MindMapTopic
        {
            Id = Guid.NewGuid().ToString("N"),
            Title = RequireText(centralTitle, "Central topic title"),
            Style = TopicStyle.ForLevel(0),
        };
        _topics.Add(root);
        RootId = root.Id;
    }

    public string Id { get; } = Guid.NewGuid().ToString("N");

    public string Name { get; set; }

    public string RootId { get; }

    public IReadOnlyList<MindMapTopic> Topics => _topics;

    public MindMapTopic Root => Find(RootId)!;

    public ConnectorKind ConnectorKind { get; set; } = ConnectorKind.Bezier;

    public MapOrientation Orientation { get; set; } = MapOrientation.Horizontal;

    public MapLayoutStyle LayoutStyle { get; set; } = MapLayoutStyle.Balanced;

    /// <summary>When true, topics with children show expand and collapse indicators.</summary>
    public bool IsExpandable { get; set; }

    public double HorizontalSpacing { get; set; } = 50;

    public double VerticalSpacing { get; set; } = 50;

    public double ZoomLevel { get; private set; } = 1.0;

    public MindMapHistory History { get; } = new();

    public MindMapTopic? Find(string id) => _topics.FirstOrDefault(t => t.Id == id);

    public bool IsCentral(MindMapTopic topic) => topic.Id == RootId;

    public IEnumerable<MindMapTopic> Children(string parentId) =>
        _topics.Where(t => t.ParentId == parentId).OrderBy(t => t.SortOrder);

    public IEnumerable<MindMapTopic> Descendants(string id)
    {
        foreach (var child in Children(id))
        {
            yield return child;
            foreach (var grandchild in Descendants(child.Id))
            {
                yield return grandchild;
            }
        }
    }

    /// <summary>A topic is visible when every ancestor is expanded (Section 7.5).</summary>
    public bool IsVisible(MindMapTopic topic)
    {
        var current = topic;
        while (current.ParentId is not null)
        {
            var parent = Find(current.ParentId);
            if (parent is null || !parent.IsExpanded)
            {
                return false;
            }

            current = parent;
        }

        return true;
    }

    public void SetZoom(double zoom) => ZoomLevel = Math.Clamp(zoom, MinZoom, MaxZoom);

    internal MindMapTopic AddTopic(string? parentId, string title, BranchSide side, int? sortOrder = null)
    {
        var siblings = parentId is null ? [] : Children(parentId).ToList();
        var level = parentId is null ? 0 : LevelOf(Find(parentId)!) + 1;
        var topic = new MindMapTopic
        {
            Id = Guid.NewGuid().ToString("N"),
            ParentId = parentId,
            Title = RequireText(title, "Topic title"),
            Side = side,
            SortOrder = sortOrder ?? siblings.Count,
            Style = StyleForLevel(level),
        };
        _topics.Add(topic);
        return topic;
    }

    internal void Remove(IEnumerable<string> ids)
    {
        var set = ids.ToHashSet();
        _topics.RemoveAll(t => set.Contains(t.Id));
    }

    internal int LevelOf(MindMapTopic topic)
    {
        var level = 0;
        var current = topic;
        while (current.ParentId is not null)
        {
            current = Find(current.ParentId)!;
            level++;
        }

        return level;
    }

    /// <summary>The style of a level, taken from an existing topic on that level so new topics match it.</summary>
    public TopicStyle StyleForLevel(int level) =>
        _topics.FirstOrDefault(t => LevelOf(t) == level)?.Style ?? TopicStyle.ForLevel(level);

    internal List<MindMapTopic> Snapshot() => _topics.Select(t => t.Clone()).ToList();

    /// <summary>
    /// Replaces topics with a snapshot. Expansion state is view state, so it is kept from the
    /// current map rather than the snapshot (Section FR-13).
    /// </summary>
    internal void Restore(IReadOnlyList<MindMapTopic> snapshot)
    {
        var expansion = _topics.ToDictionary(t => t.Id, t => t.IsExpanded);
        _topics.Clear();
        foreach (var topic in snapshot)
        {
            var copy = topic.Clone();
            if (expansion.TryGetValue(copy.Id, out var expanded))
            {
                copy.IsExpanded = expanded;
            }

            _topics.Add(copy);
        }
    }

    private static string RequireText(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{field} is required.");
        }

        return value.Trim();
    }
}
