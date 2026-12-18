using System.Windows.Input;
using Microsoft.Maui.Graphics;
using mind_map_maker.Controls;
using MindMapMaker.Models;
using MindMapMaker.Services;
using Syncfusion.Maui.Diagram;
using mind_map_maker.ViewModels;

namespace mind_map_maker;

public partial class MainPage : ContentPage
{
    private const double CornerRadius = 12;

    private readonly MindMapEditorViewModel _viewModel;

    // SfDiagram.Zoom scales relatively, so track the zoom already applied to the canvas.
    private double _appliedZoom = 1;

    private readonly RulerDrawable _horizontalRuler = new() { IsHorizontal = true };
    private readonly RulerDrawable _verticalRuler = new() { IsHorizontal = false };

    public MainPage(MindMapEditorViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        HorizontalRuler.Drawable = _horizontalRuler;
        VerticalRuler.Drawable = _verticalRuler;
        BalancedThumb.Drawable = new OrientationThumbnailDrawable { Style = MapLayoutStyle.Balanced };
        RightThumb.Drawable = new OrientationThumbnailDrawable { Style = MapLayoutStyle.Right };
        LeftThumb.Drawable = new OrientationThumbnailDrawable { Style = MapLayoutStyle.Left };
        CompactThumb.Drawable = new OrientationThumbnailDrawable { Style = MapLayoutStyle.Compact };

        viewModel.DiagramChanged += (_, _) => SyncDiagram();
        viewModel.ZoomChanged += (_, _) => ApplyZoom();
        viewModel.SelectionUpdated += (_, _) => RefreshNodeStyles();
        viewModel.FitRequested += (_, _) =>
        {
            Diagram.FitToPage();
            _appliedZoom = 1;
        };
        viewModel.ExportRequested += OnExportRequested;
        viewModel.TitleFocusRequested += (_, _) => TitleEntry.Focus();
    }

    private void SyncDiagram()
    {
        Diagram.Nodes.Clear();
        Diagram.Connectors.Clear();

        var document = _viewModel.Document;
        if (document is null)
        {
            return;
        }

        var layout = MindMapLayoutService.Calculate(document);
        var selectedId = _viewModel.SelectedTopic?.Id;
        foreach (var (id, position) in layout.Positions)
        {
            Diagram.Nodes.Add(ToNode(document, document.Find(id)!, position, selectedId));
        }

        foreach (var (parentId, childId) in layout.Links)
        {
            Diagram.Connectors.Add(new Connector
            {
                Id = $"{parentId}->{childId}",
                SourceID = parentId,
                TargetID = childId,
                Type = document.ConnectorKind == ConnectorKind.Bezier
                    ? ConnectorSegmentType.Bezier
                    : ConnectorSegmentType.Straight,
            });
        }

        ApplyZoom();
    }

    /// <summary>Updates only the node styles, so the selection outline moves without rebuilding the diagram.</summary>
    private void RefreshNodeStyles()
    {
        var document = _viewModel.Document;
        if (document is null)
        {
            return;
        }

        var selectedId = _viewModel.SelectedTopic?.Id;
        foreach (var node in Diagram.Nodes)
        {
            var topic = document.Find(node.Id);
            if (topic is not null)
            {
                node.Style = ToShapeStyle(topic.Style, node.Id == selectedId);
            }
        }
    }

    private void ApplyZoom()
    {
        var target = _viewModel.Document?.ZoomLevel ?? 1;
        Diagram.Zoom(target / _appliedZoom, null);
        _appliedZoom = target;

        _horizontalRuler.Zoom = target;
        _verticalRuler.Zoom = target;
        HorizontalRuler.Invalidate();
        VerticalRuler.Invalidate();
    }

    private static Node ToNode(MindMapDocument document, MindMapTopic topic, LayoutPoint position, string? selectedId)
    {
        var style = topic.Style;
        var isRoot = topic.Id == document.RootId;
        var hasChildren = document.Children(topic.Id).Any();

        // Expandable maps mark topics that have children with the state they are in.
        var title = document.IsExpandable && hasChildren
            ? $"{topic.Title} {(topic.IsExpanded ? "−" : "+")}"
            : topic.Title;

        return new Node
        {
            Id = topic.Id,
            // Layout positions are node centres; Syncfusion offsets are centres too.
            OffsetX = position.X,
            OffsetY = position.Y,
            Width = isRoot ? MindMapLayoutService.RootWidth : MindMapLayoutService.NodeWidth,
            Height = isRoot ? MindMapLayoutService.RootHeight : MindMapLayoutService.NodeHeight,
            Shape = style.Shape switch
            {
                TopicShape.Ellipse => new BasicShape(NodeBasicShapes.Ellipse, 0),
                TopicShape.Rectangle => new BasicShape(NodeBasicShapes.Rectangle, 0),
                _ => new BasicShape(NodeBasicShapes.Rectangle, CornerRadius),
            },
            Style = ToShapeStyle(style, topic.Id == selectedId),
            Annotations =
            {
                new ShapeAnnotation
                {
                    Content = title,
                    Style = ToTextStyle(style),
                },
            },
        };
    }

    private static ShapeStyle ToShapeStyle(TopicStyle style, bool isSelected)
    {
        var shapeStyle = new ShapeStyle
        {
            Fill = Color.FromArgb(style.FillColor),
            StrokeColor = Color.FromArgb(style.StrokeColor),
            StrokeWidth = style.StrokeThickness,
            Opacity = style.Opacity,
        };

        // A selected topic gets a dashed outline; otherwise the chosen stroke type applies.
        var dash = isSelected ? "4,3" : DashFor(style.StrokePattern);
        if (dash is not null)
        {
            shapeStyle.StrokeDashArray = dash;
        }

        return shapeStyle;
    }

    private static string? DashFor(StrokePattern pattern) => pattern switch
    {
        StrokePattern.Dashed => "6,4",
        StrokePattern.Dotted => "1,3",
        _ => null,
    };

    private static TextStyle ToTextStyle(TopicStyle style) => new()
    {
        FontSize = style.FontSize,
        FontFamily = style.FontFamily,
        Bold = style.IsBold,
        Italic = style.IsItalic,
        // Text opacity is applied through the alpha of the text colour.
        Color = Color.FromArgb(style.TextColor).WithAlpha((float)style.TextOpacity),
    };

    private void OnDiagramSelectionChanged(object? sender, DiagramSelectionChangedEventArgs e)
    {
        var nodeId = e.SelectedNodes?.FirstOrDefault()?.Id;
        _viewModel.SelectTopic(nodeId);
    }

    private async void OnExportRequested(object? sender, EventArgs e)
    {
        var document = _viewModel.Document;
        if (document is null)
        {
            return;
        }

        var dataUrl = await Diagram.ExportDiagram(new DiagramExportOptions
        {
            Format = DiagramExportFormat.Png,
            FileName = document.Name,
            Region = DiagramExportRegion.Content,
        });

        var base64 = dataUrl[(dataUrl.IndexOf(',') + 1)..];
        var path = Path.Combine(FileSystem.Current.AppDataDirectory, $"{document.Name}.png");
        await File.WriteAllBytesAsync(path, Convert.FromBase64String(base64));
        await DisplayAlertAsync("Export Diagram", $"Saved to {path}", "OK");
    }

    private void OnTitleCommitted(object? sender, EventArgs e)
    {
        if (sender is Entry entry)
        {
            _viewModel.SelectedTitle = entry.Text ?? string.Empty;
        }
    }

    private void OnOutlineSelectionChanged(object? sender, Syncfusion.Maui.ListView.ItemSelectionChangedEventArgs e)
    {
        if (e.AddedItems.FirstOrDefault() is OutlineRow row)
        {
            _viewModel.ShowTopicCommand.Execute(row);
        }
    }

    private void OnSearchResultSelectionChanged(object? sender, Syncfusion.Maui.ListView.ItemSelectionChangedEventArgs e)
    {
        if (e.AddedItems.FirstOrDefault() is MindMapTopic topic)
        {
            _viewModel.ShowSearchResultCommand.Execute(topic);
        }
    }

    private void OnSessionMapSelectionChanged(object? sender, Syncfusion.Maui.ListView.ItemSelectionChangedEventArgs e)
    {
        if (e.AddedItems.FirstOrDefault() is MindMapDocument map)
        {
            _viewModel.ActivateMapCommand.Execute(map);
        }
    }

    private void OnSampleSelectionChanged(object? sender, Syncfusion.Maui.ListView.ItemSelectionChangedEventArgs e)
    {
        if (e.AddedItems.FirstOrDefault() is SampleOption sample)
        {
            _viewModel.OpenSampleCommand.Execute(sample);
        }
    }

    private async void OnFileMenuClicked(object? sender, EventArgs e)
    {
        var choice = await DisplayActionSheetAsync("File", "Cancel", null,
            "New Mind Map", "Sample Maps", "Export as PNG", "Delete This Map");
        switch (choice)
        {
            case "New Mind Map": Run(_viewModel.OpenNewMapCommand); break;
            case "Sample Maps": Run(_viewModel.OpenSamplesCommand); break;
            case "Export as PNG": Run(_viewModel.OpenExportCommand); break;
            case "Delete This Map": Run(_viewModel.DeleteMapCommand); break;
        }
    }

    private async void OnEditMenuClicked(object? sender, EventArgs e)
    {
        var choice = await DisplayActionSheetAsync("Edit", "Cancel", null,
            "Undo", "Redo", "Add Sibling", "Delete Topic", "Move Up", "Move Down");
        switch (choice)
        {
            case "Undo": Run(_viewModel.UndoCommand); break;
            case "Redo": Run(_viewModel.RedoCommand); break;
            case "Add Sibling": Run(_viewModel.AddSiblingCommand); break;
            case "Delete Topic": Run(_viewModel.DeleteSelectedCommand); break;
            case "Move Up": Run(_viewModel.MoveUpCommand); break;
            case "Move Down": Run(_viewModel.MoveDownCommand); break;
        }
    }

    private async void OnViewMenuClicked(object? sender, EventArgs e)
    {
        var choice = await DisplayActionSheetAsync("View", "Cancel", null,
            "Zoom In", "Zoom Out", "Fit To Screen", "Expand All", "Collapse All");
        switch (choice)
        {
            case "Zoom In": Run(_viewModel.ZoomInCommand); break;
            case "Zoom Out": Run(_viewModel.ZoomOutCommand); break;
            case "Fit To Screen": Run(_viewModel.FitToScreenCommand); break;
            case "Expand All": Run(_viewModel.ExpandAllCommand); break;
            case "Collapse All": Run(_viewModel.CollapseAllCommand); break;
        }
    }

    private async void OnWindowMenuClicked(object? sender, EventArgs e)
    {
        var choice = await DisplayActionSheetAsync("Window", "Cancel", null, "Toggle Properties");
        if (choice == "Toggle Properties")
        {
            Run(_viewModel.TogglePropertiesCommand);
        }
    }

    private void OnAddLeftBranchClicked(object? sender, EventArgs e) => _viewModel.AddBranch(BranchSide.Left);

    private void OnAddRightBranchClicked(object? sender, EventArgs e) => _viewModel.AddBranch(BranchSide.Right);

    private static void Run(ICommand command)
    {
        if (command.CanExecute(null))
        {
            command.Execute(null);
        }
    }
}
