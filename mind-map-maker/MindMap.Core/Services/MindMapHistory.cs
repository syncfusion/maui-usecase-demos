using MindMapMaker.Core.Models;

namespace MindMapMaker.Core.Services;

/// <summary>
/// Undo and redo for one map. Each command keeps the topic list before and after the change.
/// Holds at most <see cref="Capacity"/> commands (Section 10.4).
/// </summary>
public sealed class MindMapHistory
{
    public const int Capacity = 100;

    private readonly List<Entry> _undo = [];
    private readonly List<Entry> _redo = [];

    public bool CanUndo => _undo.Count > 0;

    public bool CanRedo => _redo.Count > 0;

    public string? UndoName => _undo.Count > 0 ? _undo[^1].Name : null;

    public string? RedoName => _redo.Count > 0 ? _redo[^1].Name : null;

    internal void Record(string name, IReadOnlyList<MindMapTopic> before, IReadOnlyList<MindMapTopic> after)
    {
        _undo.Add(new Entry(name, before, after));
        _redo.Clear();
        if (_undo.Count > Capacity)
        {
            _undo.RemoveAt(0);
        }
    }

    public void Undo(MindMapDocument document)
    {
        if (!CanUndo)
        {
            return;
        }

        var entry = _undo[^1];
        _undo.RemoveAt(_undo.Count - 1);
        document.Restore(entry.Before);
        _redo.Add(entry);
    }

    public void Redo(MindMapDocument document)
    {
        if (!CanRedo)
        {
            return;
        }

        var entry = _redo[^1];
        _redo.RemoveAt(_redo.Count - 1);
        document.Restore(entry.After);
        _undo.Add(entry);
    }

    private sealed record Entry(string Name, IReadOnlyList<MindMapTopic> Before, IReadOnlyList<MindMapTopic> After);
}
