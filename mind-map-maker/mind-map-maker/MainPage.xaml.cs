using System.Windows.Input;
using Microsoft.Maui.Graphics;
using mind_map_maker.Controls;
using MindMapMaker.Models;
using MindMapMaker.Services;
using Syncfusion.Maui.Diagram;
using Syncfusion.Maui.Inputs;
using mind_map_maker.ViewModels;

namespace mind_map_maker;

public partial class MainPage : ContentPage
{
    private const double CornerRadius = 12;

    // Fixed position of the central topic on the canvas, so adding or moving nodes never shifts the tree.
    private const double SceneOriginX = 1000;
    private const double SceneOriginY = 600;

    private const string AddLeftName = "addLeft";
    private const string AddRightName = "addRight";
    private const string AddChildName = "add";
    private const string DeleteName = "delete";
    private const string HandlePrefix = "handle:";
    private const double HandleSize = 24;
    private const double HandleGap = 10;
    private const double MobileBreakpoint = 700;

    private const string LeftArrow = "M11.924,6.202 L4.633,6.202 L4.633,9.266 L0,4.633 L4.632,0 L4.632,3.551 L11.923,3.551 L11.923,6.202Z";
    private const string RightArrow = "M0,3.063 L7.292,3.063 L7.292,0 L11.924,4.633 L7.292,9.266 L7.292,5.714 L0.001,5.714 L0.001,3.063Z";
    private const string DeleteIcon = "M 7.04 22.13 L 92.95 22.13 L 92.95 88.8 C 92.95 91.92 91.55 94.58 88.76 96.74 C 85.97 98.91 82.55 100 78.52 100 L 21.48 100 C 17.45 100 14.03 98.91 11.24 96.74 C 8.45 94.58 7.04 91.92 7.04 88.8 z M 32.22 0 L 67.78 0 L 75.17 5.47 L 100 5.47 L 100 16.67 L 0 16.67 L 0 5.47 L 24.83 5.47 z";

    private readonly MindMapEditorViewModel _viewModel;
    private Syncfusion.Maui.Buttons.SfButton? _openMenuButton;
    private VisualElement? _openMenuPanel;

    // SfDiagram.Zoom scales relatively, so track the zoom already applied to the canvas.
    private double _appliedZoom = 1;

    // The orientation and layout style the view was last fitted to.
    private (MapOrientation Orientation, MapLayoutStyle LayoutStyle)? _fittedLayout;

    private readonly RulerDrawable _horizontalRuler = new() { IsHorizontal = true };
    private readonly RulerDrawable _verticalRuler = new() { IsHorizontal = false };

    public MainPage(MindMapEditorViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
        PropertiesPanel.BindingContext = viewModel;

        HorizontalRuler.Drawable = _horizontalRuler;
        VerticalRuler.Drawable = _verticalRuler;
        BalancedThumb.Drawable = new OrientationThumbnailDrawable { Style = MapLayoutStyle.Balanced };
        RightThumb.Drawable = new OrientationThumbnailDrawable { Style = MapLayoutStyle.Right };
        LeftThumb.Drawable = new OrientationThumbnailDrawable { Style = MapLayoutStyle.Left };
        CompactThumb.Drawable = new OrientationThumbnailDrawable { Style = MapLayoutStyle.Compact };

        viewModel.DiagramChanged += (_, _) => SyncDiagram();
        viewModel.RowRenameRequested += OnRowRenameRequested;
        viewModel.ZoomChanged += (_, _) => ApplyZoom();
        viewModel.SelectionUpdated += (_, _) => RefreshNodeStyles();
        Diagram.PositionChanged += (_, e) =>
        {
            _viewModel.SelectTopic(e.Node.Id);
            RefreshHandles();
        };
        Diagram.TextEdited += (_, e) =>
        {
            if (e.Node is { } node && e.Content is { Length: > 0 } text)
            {
                var title = text.EndsWith(" +", StringComparison.Ordinal) || text.EndsWith(" −", StringComparison.Ordinal)
                    ? text[..^2]
                    : text;
                _viewModel.RenameTopic(node.Id, title);
            }
        };
        viewModel.FitRequested += (_, _) =>
        {
            Diagram.FitToPage();
            _appliedZoom = 1;
        };
        viewModel.ExportRequested += OnExportRequested;
        SizeChanged += OnPageSizeChanged;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // The view model opened the sample before this page subscribed, so draw the map once now.
        SyncDiagram();
    }

    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        var isMobile = Width > 0 && Width < MobileBreakpoint;
        if (isMobile == _viewModel.IsMobileLayout)
        {
            return;
        }

        _viewModel.IsMobileLayout = isMobile;
        ApplyLayoutMode(isMobile);
    }

    /// <summary>
    /// Switches the page between the desktop and phone layouts. Rows that only exist on desktop collapse,
    /// and the one properties panel moves between the side column and the bottom sheet.
    /// </summary>
    private void ApplyLayoutMode(bool isMobile)
    {
        RootGrid.RowDefinitions[0].Height = isMobile ? 0 : 35;
        RootGrid.RowDefinitions[2].Height = isMobile ? 0 : 48;
        RulerGrid.RowDefinitions[0].Height = isMobile ? 0 : 24;
        RulerGrid.ColumnDefinitions[0].Width = isMobile ? 0 : 24;
        PropertiesPanel.WidthRequest = isMobile ? -1 : 270;
        OutlineList.SelectionGesture = isMobile
            ? Syncfusion.Maui.ListView.TouchGesture.DoubleTap
            : Syncfusion.Maui.ListView.TouchGesture.Tap;

        if (isMobile)
        {
            PropertiesHost.Content = null;
            MobileSheet.BottomSheetContent = PropertiesPanel;
        }
        else
        {
            MobileSheet.BottomSheetContent = null;
            PropertiesHost.Content = PropertiesPanel;
        }

        // The canvas size changes with the layout, so fit the map again once it has been laid out.
        Dispatcher.Dispatch(() =>
        {
            Diagram.FitToPage();
            _appliedZoom = 1;
        });
    }

    /// <summary>
    /// Brings the diagram in line with the document without rebuilding it: existing nodes and connectors
    /// are updated in place, new ones are added, and removed ones are taken out. Connectors are added
    /// after their nodes so they stay attached.
    /// </summary>
    private void SyncDiagram()
    {
        var document = _viewModel.Document;
        if (document is null)
        {
            Diagram.Nodes.Clear();
            Diagram.Connectors.Clear();
            return;
        }

        var layout = MindMapLayoutService.Calculate(document);
        var wantedLinks = layout.Links.Select(l => $"{l.ParentId}->{l.ChildId}").ToHashSet();
        foreach (var connector in Diagram.Connectors.ToList())
        {
            if (!wantedLinks.Contains(connector.Id))
            {
                Diagram.Connectors.Remove(connector);
            }
        }

        var wantedNodes = layout.Positions.Keys.ToHashSet();
        foreach (var node in Diagram.Nodes.ToList())
        {
            if (!wantedNodes.Contains(node.Id))
            {
                Diagram.Nodes.Remove(node);
            }
        }

        foreach (var (id, centre) in layout.Positions)
        {
            var position = new LayoutPoint(centre.X + SceneOriginX, centre.Y + SceneOriginY);
            var topic = document.Find(id)!;
            var existing = Diagram.Nodes.FirstOrDefault(n => n.Id == id);
            if (existing is null)
            {
                Diagram.Nodes.Add(ToNode(document, topic, position));
            }
            else
            {
                // Replacing the shape object on a node does not redraw it, so rebuild the node when its shape changes.
                var shape = ToBasicShape(topic.Style.Shape);
                if (existing.Shape is not BasicShape current || current.Shape != shape.Shape || current.CornerRadius != shape.CornerRadius)
                {
                    // Links are re-added below; a kept connector would stay detached from the new node.
                    foreach (var link in Diagram.Connectors.Where(c => c.SourceID == id || c.TargetID == id).ToList())
                    {
                        Diagram.Connectors.Remove(link);
                    }

                    Diagram.Nodes.Remove(existing);
                    Diagram.Nodes.Add(ToNode(document, topic, position));
                    continue;
                }

                existing.OffsetX = position.X;
                existing.OffsetY = position.Y;
                existing.Style = ToShapeStyle(topic.Style);
                if (existing.Annotations.FirstOrDefault() is ShapeAnnotation label)
                {
                    label.Content = ToLabel(document, topic);
                    label.Style = ToTextStyle(topic.Style);
                }
            }
        }

        foreach (var (parentId, childId) in layout.Links)
        {
            var linkId = $"{parentId}->{childId}";
            var segmentType = document.ConnectorKind == ConnectorKind.Bezier
                ? ConnectorSegmentType.Bezier
                : ConnectorSegmentType.Straight;

            var existingConnector = Diagram.Connectors.FirstOrDefault(c => c.Id == linkId);
            if (existingConnector is not null)
            {
                existingConnector.Type = segmentType;
                continue;
            }

            Diagram.Connectors.Add(new Connector
            {
                Id = linkId,
                SourceID = parentId,
                TargetID = childId,
                Style = new ShapeStyle
                {
                    StrokeColor = Color.FromArgb(document.Find(childId)!.Style.StrokeColor),
                    StrokeWidth = 2,
                },
                Type = segmentType,
            });
        }

        RefreshHandles();

        // Refit only when the orientation or layout style changes, so adding nodes keeps the view still.
        var layoutKey = (document.Orientation, document.LayoutStyle);
        if (_fittedLayout != layoutKey)
        {
            _fittedLayout = layoutKey;
            // Fit after the canvas is laid out; fitting earlier, at zero size, leaves the map off screen.
            Dispatcher.Dispatch(() =>
            {
                Diagram.FitToPage();
                _appliedZoom = 1;
            });
        }
    }

    /// <summary>Updates only the node styles, so the selection outline moves without rebuilding the diagram.</summary>
    private void RefreshNodeStyles()
    {
        var document = _viewModel.Document;
        if (document is null)
        {
            return;
        }

        foreach (var node in Diagram.Nodes)
        {
            var topic = document.Find(node.Id);
            if (topic is not null)
            {
                node.Style = ToShapeStyle(topic.Style);
            }
        }

        RefreshHandles();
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

    private static Node ToNode(MindMapDocument document, MindMapTopic topic, LayoutPoint position)
    {
        var style = topic.Style;
        var isRoot = topic.Id == document.RootId;

        return new Node
        {
            Id = topic.Id,
            Data = topic,
            Constraints = NodeConstraints.Default,
            // Layout positions are node centres; Syncfusion offsets are centres too.
            OffsetX = position.X,
            OffsetY = position.Y,
            Width = isRoot ? MindMapLayoutService.RootWidth : MindMapLayoutService.NodeWidth,
            Height = isRoot ? MindMapLayoutService.RootHeight : MindMapLayoutService.NodeHeight,
            Shape = ToBasicShape(style.Shape),
            Style = ToShapeStyle(style),
            Annotations =
            {
                new ShapeAnnotation
                {
                    Content = ToLabel(document, topic),
                    Style = ToTextStyle(style),
                },
            },
        };
    }

    private static string ToLabel(MindMapDocument document, MindMapTopic topic)
    {
        // Expandable maps mark topics that have children with the state they are in.
        var hasChildren = document.Children(topic.Id).Any();
        return document.IsExpandable && hasChildren
            ? $"{topic.Title} {(topic.IsExpanded ? "−" : "+")}"
            : topic.Title;
    }

    private static BasicShape ToBasicShape(TopicShape shape) => shape switch
    {
        TopicShape.Ellipse => new BasicShape(NodeBasicShapes.Ellipse, 0),
        TopicShape.Rectangle => new BasicShape(NodeBasicShapes.Rectangle, 0),
        TopicShape.RoundedRectangle => new BasicShape { Shape = NodeBasicShapes.Rectangle, CornerRadius = CornerRadius },
        TopicShape.Diamond => new BasicShape(NodeBasicShapes.Diamond, 0),
        TopicShape.Hexagon => new BasicShape(NodeBasicShapes.Hexagon, 0),
        TopicShape.Octagon => new BasicShape(NodeBasicShapes.Octagon, 0),
        TopicShape.Pentagon => new BasicShape(NodeBasicShapes.Pentagon, 0),
        TopicShape.Triangle => new BasicShape(NodeBasicShapes.Triangle, 0),
        TopicShape.Star => new BasicShape(NodeBasicShapes.Star, 0),
        TopicShape.Parallelogram => new BasicShape(NodeBasicShapes.Parallelogram, 0),
        TopicShape.Decagon => new BasicShape(NodeBasicShapes.Decagon, 0),
        TopicShape.Trapezoid => new BasicShape(NodeBasicShapes.Trapezoid, 0),
        _ => new BasicShape(NodeBasicShapes.Cylinder, 0),
    };

    private static ShapeStyle ToShapeStyle(TopicStyle style)
    {
        var shapeStyle = new ShapeStyle
        {
            Fill = Color.FromArgb(style.FillColor),
            StrokeColor = Color.FromArgb(style.StrokeColor),
            StrokeWidth = style.StrokeThickness,
            Opacity = style.Opacity,
        };

        shapeStyle.StrokeDashArray = DashFor(style.StrokePattern);

        return shapeStyle;
    }

    // Solid uses a dash with no gap. An empty value does not replace an earlier dash pattern in place,
    // so a dashed topic set back to Solid kept its dashes.
    private static string DashFor(StrokePattern pattern) => pattern switch
    {
        StrokePattern.Dashed => "6,4",
        StrokePattern.Dotted => "1,3",
        _ => "1,0",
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
        if (nodeId is not null && nodeId.StartsWith(HandlePrefix, StringComparison.Ordinal))
        {
            RunHandle(nodeId);
            return;
        }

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

    private void OnFillColorChanged(object? sender, ColorChangedEventArgs e)
    {
        if (e.NewColor is not null && e.NewColor != _viewModel.FillColorValue)
        {
            _viewModel.FillColorValue = e.NewColor;
        }
    }

    private void OnStrokeColorChanged(object? sender, ColorChangedEventArgs e)
    {
        if (e.NewColor is not null && e.NewColor != _viewModel.StrokeColorValue)
        {
            _viewModel.StrokeColorValue = e.NewColor;
        }
    }

    private void OnTextColorChanged(object? sender, ColorChangedEventArgs e)
    {
        if (e.NewColor is not null && e.NewColor != _viewModel.TextColorValue)
        {
            _viewModel.TextColorValue = e.NewColor;
        }
    }

    private void OnOutlineSelectionChanged(object? sender, Syncfusion.Maui.ListView.ItemSelectionChangedEventArgs e)
    {
        if (e.AddedItems.FirstOrDefault() is OutlineRow row)
        {
            _viewModel.ShowTopicCommand.Execute(row);

            // On phones the list selects by double tap, so the selection opens the row menu.
            if (_viewModel.IsMobileLayout)
            {
                OutlineRowMenuPopup.Show();
            }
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
        anchor.Background = new SolidColorBrush(Colors.White);
        anchor.TextColor = Color.FromArgb("#0869DC");
        anchor.CornerRadius = 6;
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
            _openMenuButton.Background = new SolidColorBrush(Color.FromArgb("#046AE5"));
            _openMenuButton.TextColor = Colors.White;
            _openMenuButton.CornerRadius = 0;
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

    // Closes the phone row menu once one of its items has been chosen.
    private void OnRowMenuItemTapped(object? sender, Microsoft.Maui.Controls.TappedEventArgs e) =>
        OutlineRowMenuPopup.IsOpen = false;

    private async void OnRowRenameRequested(object? sender, OutlineRow row)
    {
        var title = await DisplayPromptAsync("Rename", "Topic title", "OK", "Cancel", initialValue: row.Title);
        if (!string.IsNullOrWhiteSpace(title))
        {
            _viewModel.RenameTopic(row.TopicId, title);
        }
    }

    /// <summary>
    /// Glyph handles beside the selected topic, drawn as diagram nodes. The root offers ⬅ and ➡ adds.
    /// A branch topic offers an add on its outer side and 🗑 on its inner side.
    /// </summary>
    private void RefreshHandles()
    {
        foreach (var handle in Diagram.Nodes.Where(n => n.Id.StartsWith(HandlePrefix, StringComparison.Ordinal)).ToList())
        {
            Diagram.Nodes.Remove(handle);
        }

        var document = _viewModel.Document;
        var selected = _viewModel.SelectedTopic;
        if (document is null || selected is null || _viewModel.IsTextView)
        {
            return;
        }

        var anchor = Diagram.Nodes.FirstOrDefault(n => n.Id == selected.Id);
        if (anchor is null)
        {
            return;
        }

        var reach = anchor.Width / 2 + HandleGap + HandleSize / 2;
        if (selected.Id == document.RootId)
        {
            AddHandle(AddLeftName, "⬅", selected.Id, anchor.OffsetX - reach, anchor.OffsetY);
            AddHandle(AddRightName, "➡", selected.Id, anchor.OffsetX + reach, anchor.OffsetY);
            return;
        }

        var main = selected;
        while (main.ParentId is { } parentId && parentId != document.RootId)
        {
            main = document.Find(parentId)!;
        }

        var onLeft = MindMapLayoutService.SideOf(document, main) == BranchSide.Left;
        var outer = onLeft ? anchor.OffsetX - reach : anchor.OffsetX + reach;
        var inner = onLeft ? anchor.OffsetX + reach : anchor.OffsetX - reach;
        AddHandle(AddChildName, onLeft ? "⬅" : "➡", selected.Id, outer, anchor.OffsetY);
        AddHandle(DeleteName, "🗑", selected.Id, inner, anchor.OffsetY);
    }

    private void AddHandle(string action, string glyph, string topicId, double x, double y)
    {
        Diagram.Nodes.Add(new Node
        {
            Id = $"{HandlePrefix}{action}:{topicId}",
            Constraints = NodeConstraints.Select,
            OffsetX = x,
            OffsetY = y,
            Width = HandleSize,
            Height = HandleSize,
            Shape = new BasicShape(NodeBasicShapes.Ellipse, 0),
            Style = new ShapeStyle { Fill = Colors.Black, StrokeColor = Colors.Transparent, StrokeWidth = 0 },
            Annotations =
            {
                new ShapeAnnotation
                {
                    Content = glyph,
                    Style = new TextStyle { FontSize = 16, Bold = true, Color = Colors.White },
                },
            },
        });
    }

    /// <summary>Runs the action of a tapped glyph handle. The id is "handle:action:topicId".</summary>
    private void RunHandle(string handleId)
    {
        var parts = handleId.Split(':', 3);
        var topicId = parts[2];
        switch (parts[1])
        {
            case AddLeftName:
                _viewModel.AddBranch(BranchSide.Left);
                break;
            case AddRightName:
                _viewModel.AddBranch(BranchSide.Right);
                break;
            case AddChildName:
                _viewModel.AddChild(topicId);
                break;
            case DeleteName:
                _viewModel.DeleteTopicById(topicId);
                break;
        }
    }

    private static void Run(ICommand command)
    {
        if (command.CanExecute(null))
        {
            command.Execute(null);
        }
    }
}
