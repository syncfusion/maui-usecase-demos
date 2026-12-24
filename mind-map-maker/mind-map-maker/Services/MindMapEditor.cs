using MindMapMaker.Models;

namespace MindMapMaker.Services;

/// <summary>
/// Commands that change a map. Each undoable command records one history entry. View state
/// (expand, collapse) changes the model without an entry (FR-13).
/// </summary>
public static class MindMapEditor
{
    public static MindMapTopic AddMainTopic(MindMapDocument document, string title, BranchSide? side = null)
    {
        return Undoable(document, "Add topic", () =>
        {
            var resolved = side ?? PreferredSide(document);
            // A new main topic must be visible, so the central topic is expanded to show it.
            document.Root.IsExpanded = true;
            return document.AddTopic(document.RootId, title, resolved);
        });
    }

    public static MindMapTopic AddSubtopic(MindMapDocument document, string parentId, string title)
    {
        var parent = Require(document, parentId);
        return Undoable(document, "Add subtopic", () =>
        {
            parent.IsExpanded = true;
            return document.AddTopic(parent.Id, title, parent.Side);
        });
    }

    public static MindMapTopic AddSibling(MindMapDocument document, string siblingId, string title)
    {
        var selected = Require(document, siblingId);
        if (document.IsCentral(selected))
        {
            throw new InvalidOperationException("The central topic has no siblings.");
        }

        return Undoable(document, "Add sibling", () =>
        {
            foreach (var later in document.Children(selected.ParentId!).Where(t => t.SortOrder > selected.SortOrder))
            {
                later.SortOrder++;
            }

            return document.AddTopic(selected.ParentId, title, selected.Side, selected.SortOrder + 1);
        });
    }

    /// <summary>Deletes a topic and all its descendants. Returns how many topics were removed.</summary>
    public static int Delete(MindMapDocument document, string topicId)
    {
        var topic = Require(document, topicId);
        if (document.IsCentral(topic))
        {
            throw new InvalidOperationException("The central topic cannot be deleted.");
        }

        var removed = document.Descendants(topic.Id).Select(t => t.Id).Append(topic.Id).ToList();
        Undoable(document, "Delete topic", () =>
        {
            document.Remove(removed);
            Renumber(document, topic.ParentId!);
            return 0;
        });
        return removed.Count;
    }

    public static void SetTitle(MindMapDocument document, string topicId, string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("A topic title cannot be blank.");
        }

        var topic = Require(document, topicId);
        if (topic.Title == title.Trim())
        {
            return;
        }

        Undoable(document, "Edit title", () =>
        {
            topic.Title = title.Trim();
        });
    }

    public static void SetStyle(MindMapDocument document, string topicId, TopicStyle style)
    {
        var topic = Require(document, topicId);
        if (topic.Style == style)
        {
            return;
        }

        Undoable(document, "Edit style", () =>
        {
            topic.Style = style;
        });
    }

    /// <summary>Applies a style change to every topic on one hierarchy level. Topics on other levels are not changed.</summary>
    public static void SetLevelStyle(MindMapDocument document, int level, Func<TopicStyle, TopicStyle> change)
    {
        var topics = document.Topics.Where(t => document.LevelOf(t) == level).ToList();
        if (topics.All(t => change(t.Style) == t.Style))
        {
            return;
        }

        Undoable(document, "Edit style", () =>
        {
            foreach (var topic in topics)
            {
                topic.Style = change(topic.Style);
            }
        });
    }

    /// <summary>Changes a main topic's side and moves its subtree with it (FR-08).</summary>
    public static void SetSide(MindMapDocument document, string topicId, BranchSide side)
    {
        var topic = Require(document, topicId);
        if (topic.ParentId != document.RootId)
        {
            throw new InvalidOperationException("Only main topics have a side.");
        }

        Undoable(document, "Change branch side", () =>
        {
            var resolved = side == BranchSide.Auto ? PreferredSide(document, excluding: topic.Id) : side;
            topic.Side = resolved;
            foreach (var descendant in document.Descendants(topic.Id))
            {
                descendant.Side = resolved;
            }
        });
    }

    /// <summary>Swaps the topic with its previous or next sibling (FR-04, Section 6.6).</summary>
    public static void Move(MindMapDocument document, string topicId, int direction)
    {
        var topic = Require(document, topicId);
        if (document.IsCentral(topic))
        {
            return;
        }

        var siblings = document.Children(topic.ParentId!).ToList();
        var index = siblings.FindIndex(t => t.Id == topic.Id);
        var target = index + direction;
        if (target < 0 || target >= siblings.Count)
        {
            return;
        }

        Undoable(document, direction < 0 ? "Move up" : "Move down", () =>
        {
            (siblings[index].SortOrder, siblings[target].SortOrder) =
                (siblings[target].SortOrder, siblings[index].SortOrder);
        });
    }

    public static void Expand(MindMapDocument document, string topicId) => Require(document, topicId).IsExpanded = true;

    public static void Collapse(MindMapDocument document, string topicId) => Require(document, topicId).IsExpanded = false;

    public static void ExpandAll(MindMapDocument document)
    {
        foreach (var topic in document.Topics)
        {
            topic.IsExpanded = true;
        }
    }

    public static void CollapseAll(MindMapDocument document)
    {
        foreach (var topic in document.Topics.Where(t => document.Children(t.Id).Any()))
        {
            topic.IsExpanded = false;
        }
    }

    /// <summary>Expands every ancestor so that the topic becomes visible (search, FR-16).</summary>
    public static void Reveal(MindMapDocument document, string topicId)
    {
        var current = Require(document, topicId);
        while (current.ParentId is not null)
        {
            current = Require(document, current.ParentId);
            current.IsExpanded = true;
        }
    }

    /// <summary>Main topic side rule (Section 5.3): the side with fewer main topics; a tie goes right.</summary>
    internal static BranchSide PreferredSide(MindMapDocument document, string? excluding = null)
    {
        var mains = document.Children(document.RootId).Where(t => t.Id != excluding).ToList();
        var left = mains.Count(t => t.Side == BranchSide.Left);
        var right = mains.Count - left;
        return left < right ? BranchSide.Left : BranchSide.Right;
    }

    private static MindMapTopic Require(MindMapDocument document, string topicId) =>
        document.Find(topicId) ?? throw new ArgumentException($"Topic '{topicId}' does not exist.");

    private static void Renumber(MindMapDocument document, string parentId)
    {
        var order = 0;
        foreach (var sibling in document.Children(parentId))
        {
            sibling.SortOrder = order++;
        }
    }

    private static T Undoable<T>(MindMapDocument document, string name, Func<T> change)
    {
        var before = document.Snapshot();
        var result = change();
        document.History.Record(name, before, document.Snapshot());
        return result;
    }

    private static void Undoable(MindMapDocument document, string name, Action change) =>
        Undoable(document, name, () =>
        {
            change();
            return 0;
        });
}
