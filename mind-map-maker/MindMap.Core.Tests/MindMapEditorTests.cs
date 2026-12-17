using MindMapMaker.Core.Models;
using MindMapMaker.Core.Services;
using Xunit;

namespace MindMapMaker.Core.Tests;

public class MindMapEditorTests
{
    private static MindMapDocument NewMap() => new("Test", "Central");

    [Fact]
    public void AddMainTopic_BalancesSidesAndTiesGoRight()
    {
        var doc = NewMap();

        var first = MindMapEditor.AddMainTopic(doc, "A");
        var second = MindMapEditor.AddMainTopic(doc, "B");
        var third = MindMapEditor.AddMainTopic(doc, "C");

        Assert.Equal(BranchSide.Right, first.Side);
        Assert.Equal(BranchSide.Left, second.Side);
        Assert.Equal(BranchSide.Right, third.Side);
    }

    [Fact]
    public void AddSubtopic_ExpandsParentAndInheritsSide()
    {
        var doc = NewMap();
        var main = MindMapEditor.AddMainTopic(doc, "Main");
        MindMapEditor.Collapse(doc, main.Id);

        var sub = MindMapEditor.AddSubtopic(doc, main.Id, "Sub");

        Assert.True(main.IsExpanded);
        Assert.Equal(main.Side, sub.Side);
        Assert.Equal(0, sub.SortOrder);
    }

    [Fact]
    public void AddSibling_InsertsAfterSelectedAndRenumbersLaterSiblings()
    {
        var doc = NewMap();
        var a = MindMapEditor.AddMainTopic(doc, "A");
        var b = MindMapEditor.AddMainTopic(doc, "B");

        var between = MindMapEditor.AddSibling(doc, a.Id, "Between");

        Assert.Equal(new[] { a.Id, between.Id, b.Id }, doc.Children(doc.RootId).Select(t => t.Id).ToArray());
        Assert.Equal(new[] { 0, 1, 2 }, doc.Children(doc.RootId).Select(t => t.SortOrder).ToArray());
    }

    [Fact]
    public void AddSibling_IsRejectedForCentralTopic()
    {
        var doc = NewMap();

        Assert.Throws<InvalidOperationException>(() => MindMapEditor.AddSibling(doc, doc.RootId, "X"));
    }

    [Fact]
    public void Delete_RemovesDescendantsAndUndoRestoresThem()
    {
        var doc = NewMap();
        var main = MindMapEditor.AddMainTopic(doc, "Main");
        MindMapEditor.AddSubtopic(doc, main.Id, "Sub 1");
        MindMapEditor.AddSubtopic(doc, main.Id, "Sub 2");

        var removed = MindMapEditor.Delete(doc, main.Id);

        Assert.Equal(3, removed);
        Assert.Single(doc.Topics);

        doc.History.Undo(doc);

        Assert.Equal(4, doc.Topics.Count);
        Assert.Equal(2, doc.Children(main.Id).Count());
    }

    [Fact]
    public void Delete_CentralTopicIsRejected()
    {
        var doc = NewMap();

        Assert.Throws<InvalidOperationException>(() => MindMapEditor.Delete(doc, doc.RootId));
    }

    [Fact]
    public void SetTitle_RejectsBlankAndKeepsPreviousTitle()
    {
        var doc = NewMap();
        var main = MindMapEditor.AddMainTopic(doc, "Original");

        Assert.Throws<ArgumentException>(() => MindMapEditor.SetTitle(doc, main.Id, "   "));
        Assert.Equal("Original", main.Title);
    }

    [Fact]
    public void Undo_ThenRedo_ReappliesTheChange()
    {
        var doc = NewMap();
        var main = MindMapEditor.AddMainTopic(doc, "Main");
        MindMapEditor.SetTitle(doc, main.Id, "Renamed");

        doc.History.Undo(doc);
        Assert.Equal("Main", doc.Find(main.Id)!.Title);

        doc.History.Redo(doc);
        Assert.Equal("Renamed", doc.Find(main.Id)!.Title);
    }

    [Fact]
    public void NewCommandAfterUndo_ClearsRedo()
    {
        var doc = NewMap();
        MindMapEditor.AddMainTopic(doc, "A");
        doc.History.Undo(doc);

        MindMapEditor.AddMainTopic(doc, "B");

        Assert.False(doc.History.CanRedo);
    }

    [Fact]
    public void History_KeepsAtMostOneHundredCommands()
    {
        var doc = NewMap();
        for (var i = 0; i < MindMapHistory.Capacity + 20; i++)
        {
            MindMapEditor.AddMainTopic(doc, $"T{i}");
        }

        var undone = 0;
        while (doc.History.CanUndo)
        {
            doc.History.Undo(doc);
            undone++;
        }

        Assert.Equal(MindMapHistory.Capacity, undone);
    }

    [Fact]
    public void ExpandAndCollapse_AreNotUndoable()
    {
        var doc = NewMap();
        var main = MindMapEditor.AddMainTopic(doc, "Main");
        var sub = MindMapEditor.AddSubtopic(doc, main.Id, "Sub");

        MindMapEditor.Collapse(doc, main.Id);
        doc.History.Undo(doc);

        Assert.Null(doc.Find(sub.Id));
        Assert.False(doc.Find(main.Id)!.IsExpanded);
    }

    [Fact]
    public void Move_SwapsSortOrderWithNeighbourAndUndoRestores()
    {
        var doc = NewMap();
        var a = MindMapEditor.AddMainTopic(doc, "A");
        var b = MindMapEditor.AddMainTopic(doc, "B");

        MindMapEditor.Move(doc, b.Id, -1);

        Assert.Equal(new[] { b.Id, a.Id }, doc.Children(doc.RootId).Select(t => t.Id).ToArray());

        doc.History.Undo(doc);
        Assert.Equal(new[] { a.Id, b.Id }, doc.Children(doc.RootId).Select(t => t.Id).ToArray());
    }

    [Fact]
    public void SetSide_MovesWholeSubtree()
    {
        var doc = NewMap();
        var main = MindMapEditor.AddMainTopic(doc, "Main");
        var sub = MindMapEditor.AddSubtopic(doc, main.Id, "Sub");

        MindMapEditor.SetSide(doc, main.Id, BranchSide.Left);

        Assert.Equal(BranchSide.Left, doc.Find(main.Id)!.Side);
        Assert.Equal(BranchSide.Left, doc.Find(sub.Id)!.Side);
    }

    [Fact]
    public void SetStyle_ChangesShapeFillAndFontSize()
    {
        var doc = NewMap();
        var main = MindMapEditor.AddMainTopic(doc, "Main");
        var style = main.Style with { FillColor = "#2E7D32", Shape = TopicShape.Ellipse, FontSize = 24 };

        MindMapEditor.SetStyle(doc, main.Id, style);

        Assert.Equal(style, doc.Find(main.Id)!.Style);
    }

    [Fact]
    public void ZoomIsClampedToSupportedRange()
    {
        var doc = NewMap();

        doc.SetZoom(10);
        Assert.Equal(MindMapDocument.MaxZoom, doc.ZoomLevel);

        doc.SetZoom(0.01);
        Assert.Equal(MindMapDocument.MinZoom, doc.ZoomLevel);
    }
}
