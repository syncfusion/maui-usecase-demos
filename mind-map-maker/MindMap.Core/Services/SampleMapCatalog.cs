using MindMapMaker.Core.Models;

namespace MindMapMaker.Core.Services;

/// <summary>
/// Five fixed sample maps defined in code (FR-17). Opening one creates a new copy; the
/// definition itself is never changed.
/// </summary>
public static class SampleMapCatalog
{
    private sealed record Node(string Title, params Node[] Children);

    private sealed record Sample(string Key, string Name, Node Root);

    private static readonly IReadOnlyList<Sample> Samples =
    [
        new("software", "Software Development", new Node("Mobile Application",
            new Node("UI Design", new Node("Navigation"), new Node("Themes"), new Node("Accessibility")),
            new Node("Architecture", new Node("MVVM"), new Node("Services"), new Node("Dependency Injection")),
            new Node("Data Management", new Node("Models"), new Node("Collections"), new Node("Data Binding")),
            new Node("Testing", new Node("Unit Testing"), new Node("UI Testing"), new Node("Platform Testing")),
            new Node("Deployment", new Node("Windows"), new Node("Android"), new Node("iOS"), new Node("Mac Catalyst")))),

        new("planning", "Project Planning", new Node("Website Launch",
            new Node("Scope", new Node("Goals"), new Node("Requirements")),
            new Node("Schedule", new Node("Milestones"), new Node("Dependencies")),
            new Node("Budget", new Node("Staff"), new Node("Tools")),
            new Node("Risks", new Node("Delays"), new Node("Quality")))),

        new("roadmap", "Product Roadmap", new Node("Product Roadmap",
            new Node("Now", new Node("Onboarding"), new Node("Search")),
            new Node("Next", new Node("Reports"), new Node("Integrations")),
            new Node("Later", new Node("Offline Mode"), new Node("Mobile Widgets")))),

        new("learning", "Learning Roadmap", new Node("Learn C# and .NET",
            new Node("Basics", new Node("Syntax"), new Node("Types"), new Node("Collections")),
            new Node("Application UI", new Node("XAML"), new Node("Data Binding")),
            new Node("Quality", new Node("Unit Testing"), new Node("Debugging")))),

        new("strategy", "Business Strategy", new Node("Growth Strategy",
            new Node("Market", new Node("Customers"), new Node("Competitors")),
            new Node("Offer", new Node("Pricing"), new Node("Partners")),
            new Node("Operations", new Node("Hiring"), new Node("Finance")))),
    ];

    public static IReadOnlyList<(string Key, string Name)> Catalog { get; } =
        Samples.Select(s => (s.Key, s.Name)).ToList();

    public static MindMapDocument Create(string key)
    {
        var sample = Samples.FirstOrDefault(s => s.Key == key)
            ?? throw new ArgumentException($"Unknown sample '{key}'.", nameof(key));

        var document = new MindMapDocument(sample.Name, sample.Root.Title);
        AddChildren(document, document.RootId, sample.Root, side: null);
        return document;
    }

    private static void AddChildren(MindMapDocument document, string parentId, Node node, BranchSide? side)
    {
        var index = 0;
        foreach (var child in node.Children)
        {
            // Main topics alternate sides, the same rule the editor uses (Section 5.3).
            var branchSide = side ?? (index % 2 == 0 ? BranchSide.Right : BranchSide.Left);
            var topic = document.AddTopic(parentId, child.Title, branchSide);
            AddChildren(document, topic.Id, child, branchSide);
            index++;
        }
    }
}
