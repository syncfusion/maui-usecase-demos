using MindMapMaker.Core.Models;
using MindMapMaker.Core.Services;
using Xunit;

namespace MindMapMaker.Core.Tests;

public class MindMapSessionTests
{
    [Fact]
    public void EverySample_HasCentralTopicAndSubtopics()
    {
        foreach (var (key, name) in SampleMapCatalog.Catalog)
        {
            var doc = SampleMapCatalog.Create(key);

            Assert.Equal(name, doc.Name);
            Assert.True(doc.Topics.Count > 5, $"{name} is too small");
            Assert.Equal(doc.RootId, doc.Root.Id);
        }
    }

    [Fact]
    public void OpeningSampleTwice_CreatesIndependentCopies()
    {
        var session = new MindMapSessionService();
        var key = SampleMapCatalog.Catalog[0].Key;

        var first = session.OpenSample(key);
        var second = session.OpenSample(key);
        MindMapEditor.AddMainTopic(first, "Only in first");

        Assert.NotEqual(first.Id, second.Id);
        Assert.NotEqual(first.Topics.Count, second.Topics.Count);
    }

    [Fact]
    public void CreateMap_MakesNewMapActive()
    {
        var session = new MindMapSessionService();

        var map = session.CreateMap("Plan", "Launch");

        Assert.Same(map, session.Active);
        Assert.Equal("Launch", map.Root.Title);
    }

    [Fact]
    public void CreateMap_RejectsBlankNameOrTitle()
    {
        var session = new MindMapSessionService();

        Assert.Throws<ArgumentException>(() => session.CreateMap(" ", "Central"));
        Assert.Throws<ArgumentException>(() => session.CreateMap("Name", ""));
    }

    [Fact]
    public void DeleteActiveMap_ActivatesAnotherMap()
    {
        var session = new MindMapSessionService();
        var first = session.CreateMap("First", "A");
        var second = session.CreateMap("Second", "B");

        session.Delete(second);

        Assert.Same(first, session.Active);
        Assert.Single(session.Maps);
    }

    [Fact]
    public void DeletingLastMap_OpensASampleSoSessionIsNeverEmpty()
    {
        var session = new MindMapSessionService();
        var only = session.CreateMap("Only", "A");

        session.Delete(only);

        Assert.Single(session.Maps);
        Assert.NotSame(only, session.Active);
    }

    [Fact]
    public void Zoom_IsKeptPerMapWhenSwitching()
    {
        var session = new MindMapSessionService();
        var first = session.CreateMap("First", "A");
        var second = session.CreateMap("Second", "B");
        first.SetZoom(2.0);

        session.Activate(second);
        session.Activate(first);

        Assert.Equal(2.0, session.Active!.ZoomLevel);
    }

    [Fact]
    public void Search_MatchesTitleCaseInsensitively_AndIgnoresBlankQuery()
    {
        var doc = SampleMapCatalog.Create("software");

        var hits = MindMapQueries.Search(doc, "  mvvm ");

        Assert.Single(hits);
        Assert.Equal("MVVM", hits[0].Title);
        Assert.Empty(MindMapQueries.Search(doc, "   "));
        Assert.Empty(MindMapQueries.Search(doc, "no such topic"));
    }

    [Fact]
    public void Outline_ShowsVisibleTopicsWithDepth()
    {
        var doc = new MindMapDocument("Test", "Central");
        var main = MindMapEditor.AddMainTopic(doc, "Main");
        MindMapEditor.AddSubtopic(doc, main.Id, "Sub");

        var rows = MindMapQueries.Outline(doc);
        Assert.Equal(new[] { 0, 1, 2 }, rows.Select(r => r.Depth).ToArray());

        MindMapEditor.Collapse(doc, main.Id);
        Assert.Equal(2, MindMapQueries.Outline(doc).Count);
    }

    [Fact]
    public void Reveal_ExpandsAncestorsOfSearchResult()
    {
        var doc = new MindMapDocument("Test", "Central");
        var main = MindMapEditor.AddMainTopic(doc, "Main");
        var sub = MindMapEditor.AddSubtopic(doc, main.Id, "Deep");
        MindMapEditor.Collapse(doc, main.Id);

        MindMapEditor.Reveal(doc, sub.Id);

        Assert.True(doc.IsVisible(sub));
    }
}
