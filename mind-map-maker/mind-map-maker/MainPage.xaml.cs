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
    private Syncfusion.Maui.Buttons.SfButton? _openMenuButton;
    private VisualElement? _openMenuPanel;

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

    private void OnFileMenuClicked(object? sender, EventArgs e) => ToggleMenu((Syncfusion.Maui.Buttons.SfButton)sender!, FileMenuPanel);

    private void OnEditMenuClicked(object? sender, EventArgs e) => ToggleMenu((Syncfusion.Maui.Buttons.SfButton)sender!, EditMenuPanel);

    private void OnViewMenuClicked(object? sender, EventArgs e) => ToggleMenu((Syncfusion.Maui.Buttons.SfButton)sender!, ViewMenuPanel);

    private void OnWindowMenuClicked(object? sender, EventArgs e) => ToggleMenu((Syncfusion.Maui.Buttons.SfButton)sender!, WindowMenuPanel);

    /// <summary>Opens the dropdown under the menu item, or closes it when that item is already open.</summary>
    private void ToggleMenu(Syncfusion.Maui.Buttons.SfButton anchor, VisualElement panel)
    {
        var wasOpen = _openMenuButton == anchor;
        CloseMenu();
        if (wasOpen)
        {
            return;
        }

        _openMenuButton = anchor;
        _openMenuPanel = panel;
        anchor.BackgroundColor = Color.FromArgb("#E7E7E7");
        anchor.TextColor = Color.FromArgb("#0869DC");
        // The header is 35 + 45 logical pixels tall, so the dropdown starts under the menu row.
        MenuDropdown.Margin = new Thickness(anchor.X, 80, 0, 0);
        panel.IsVisible = true;
        MenuDropdown.IsVisible = true;
        MenuScrimTop.IsVisible = true;
        MenuScrimBody.IsVisible = true;
    }

    private void CloseMenu()
    {
        if (_openMenuButton is not null)
        {
            _openMenuButton.BackgroundColor = Colors.Transparent;
            _openMenuButton.TextColor = Colors.White;
        }
        if (_openMenuPanel is not null)
        {
            _openMenuPanel.IsVisible = false;
        }
        _openMenuButton = null;
        _openMenuPanel = null;
        MenuDropdown.IsVisible = false;
        MenuScrimTop.IsVisible = false;
        MenuScrimBody.IsVisible = false;
    }

    private void OnScrimTapped(object? sender, TappedEventArgs e) => CloseMenu();

    private void OnMenuItemTapped(object? sender, TappedEventArgs e) => CloseMenu();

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
