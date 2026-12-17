namespace MindMapMaker.Core.Models;

/// <summary>One topic in a map. The model is the source of truth for the diagram.</summary>
public sealed class MindMapTopic
{
    public required string Id { get; init; }

    public string? ParentId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    /// <summary>Side for a main topic. Subtopics keep the side of their main topic.</summary>
    public BranchSide Side { get; set; } = BranchSide.Right;

    public bool IsExpanded { get; set; } = true;

    /// <summary>Position among siblings, starting at 0. Layout never changes it.</summary>
    public int SortOrder { get; set; }

    public TopicStyle Style { get; set; } = TopicStyle.ForLevel(1);

    public MindMapTopic Clone() => (MindMapTopic)MemberwiseClone();
}
