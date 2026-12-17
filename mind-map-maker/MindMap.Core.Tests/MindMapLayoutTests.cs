using MindMapMaker.Core.Models;
using MindMapMaker.Core.Services;
using Xunit;

namespace MindMapMaker.Core.Tests;

public class MindMapLayoutTests
{
    private static double ColumnStep => MindMapLayoutService.NodeWidth + 50;

    [Fact]
    public void CentralTopic_IsAtOrigin()
    {
        var doc = new MindMapDocument("Test", "Central");

        var layout = MindMapLayoutService.Calculate(doc);

        Assert.Equal(new LayoutPoint(0, 0), layout.Positions[doc.RootId]);
    }

    [Fact]
    public void MainTopics_SitOnTheirSide_AndChildrenAreOneColumnFurtherOut()
    {
        var doc = new MindMapDocument("Test", "Central");
        var right = MindMapEditor.AddMainTopic(doc, "Right");
        var left = MindMapEditor.AddMainTopic(doc, "Left");
        var child = MindMapEditor.AddSubtopic(doc, right.Id, "Child");

        var layout = MindMapLayoutService.Calculate(doc);

        Assert.True(layout.Positions[right.Id].X > 0);
        Assert.True(layout.Positions[left.Id].X < 0);
        Assert.Equal(2 * ColumnStep, layout.Positions[child.Id].X);
        Assert.Equal(ColumnStep, layout.Positions[right.Id].X);
    }

    [Fact]
    public void Parent_IsCentredOnItsVisibleChildren()
    {
        var doc = new MindMapDocument("Test", "Central");
        var main = MindMapEditor.AddMainTopic(doc, "Main");
        var first = MindMapEditor.AddSubtopic(doc, main.Id, "First");
        var last = MindMapEditor.AddSubtopic(doc, main.Id, "Last");

        var layout = MindMapLayoutService.Calculate(doc);

        var mid = (layout.Positions[first.Id].Y + layout.Positions[last.Id].Y) / 2;
        Assert.Equal(mid, layout.Positions[main.Id].Y, 6);
    }

    [Fact]
    public void VisibleTopics_NeverOverlap()
    {
        var doc = new MindMapDocument("Test", "Central");
        for (var i = 0; i < 6; i++)
        {
            var main = MindMapEditor.AddMainTopic(doc, $"Main {i}");
            for (var j = 0; j < 3; j++)
            {
                MindMapEditor.AddSubtopic(doc, main.Id, $"Sub {i}.{j}");
            }
        }

        var layout = MindMapLayoutService.Calculate(doc);
        var points = layout.Positions.Values.ToList();

        for (var i = 0; i < points.Count; i++)
        {
            for (var j = i + 1; j < points.Count; j++)
            {
                var dx = Math.Abs(points[i].X - points[j].X);
                var dy = Math.Abs(points[i].Y - points[j].Y);
                Assert.True(dx >= MindMapLayoutService.NodeWidth || dy >= MindMapLayoutService.NodeHeight,
                    $"Nodes overlap at {points[i]} and {points[j]}");
            }
        }
    }

    [Fact]
    public void CollapsedTopic_HidesChildrenFromLayoutAndKeepsThemInModel()
    {
        var doc = new MindMapDocument("Test", "Central");
        var main = MindMapEditor.AddMainTopic(doc, "Main");
        var sub = MindMapEditor.AddSubtopic(doc, main.Id, "Sub");

        MindMapEditor.Collapse(doc, main.Id);
        var layout = MindMapLayoutService.Calculate(doc);

        Assert.DoesNotContain(sub.Id, layout.Positions.Keys);
        Assert.DoesNotContain(layout.Links, l => l.ChildId == sub.Id);
        Assert.NotNull(doc.Find(sub.Id));
    }

    [Fact]
    public void Layout_DoesNotChangeSortOrder()
    {
        var doc = new MindMapDocument("Test", "Central");
        var a = MindMapEditor.AddMainTopic(doc, "A");
        var b = MindMapEditor.AddMainTopic(doc, "B");

        MindMapLayoutService.Calculate(doc);

        Assert.Equal(0, doc.Find(a.Id)!.SortOrder);
        Assert.Equal(1, doc.Find(b.Id)!.SortOrder);
    }

    [Fact]
    public void Links_ConnectEveryVisibleTopicToItsParent()
    {
        var doc = new MindMapDocument("Test", "Central");
        var main = MindMapEditor.AddMainTopic(doc, "Main");
        var sub = MindMapEditor.AddSubtopic(doc, main.Id, "Sub");

        var layout = MindMapLayoutService.Calculate(doc);

        Assert.Contains((doc.RootId, main.Id), layout.Links);
        Assert.Contains((main.Id, sub.Id), layout.Links);
    }
}
