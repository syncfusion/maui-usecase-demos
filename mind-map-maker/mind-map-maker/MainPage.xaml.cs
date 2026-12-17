using Microsoft.Maui.Graphics;
using MindMapMaker.Core.Models;
using MindMapMaker.Core.Services;
using Syncfusion.Maui.Diagram;
using mind_map_maker.ViewModels;

namespace mind_map_maker;

public partial class MainPage : ContentPage
{
    private const double CornerRadius = 12;

    private readonly MindMapEditorViewModel _viewModel;

    // SfDiagram.Zoom scales relatively, so track the zoom already applied to the canvas.
    private double _appliedZoom = 1;

    public MainPage(MindMapEditorViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        viewModel.DiagramChanged += (_, _) => SyncDiagram();
        viewModel.ZoomChanged += (_, _) => ApplyZoom();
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
        foreach (var (id, position) in layout.Positions)
        {
            Diagram.Nodes.Add(ToNode(document.Find(id)!, position));
        }

        foreach (var (parentId, childId) in layout.Links)
        {
            Diagram.Connectors.Add(new Connector
            {
                Id = $"{parentId}->{childId}",
                SourceID = parentId,
                TargetID = childId,
                Type = document.ConnectorKind == ConnectorKind.Orthogonal
                    ? ConnectorSegmentType.Orthogonal
                    : ConnectorSegmentType.Straight,
            });
        }

        ApplyZoom();
    }

    private void ApplyZoom()
    {
        var target = _viewModel.Document?.ZoomLevel ?? 1;
        Diagram.Zoom(target / _appliedZoom, null);
        _appliedZoom = target;
    }

    private static Node ToNode(MindMapTopic topic, LayoutPoint position)
    {
        var style = topic.Style;
        return new Node
        {
            Id = topic.Id,
            // Layout positions are node centres; Syncfusion offsets are centres too.
            OffsetX = position.X,
            OffsetY = position.Y,
            Width = MindMapLayoutService.NodeWidth,
            Height = MindMapLayoutService.NodeHeight,
            Shape = style.Shape switch
            {
                TopicShape.Ellipse => new BasicShape(NodeBasicShapes.Ellipse, 0),
                TopicShape.Rectangle => new BasicShape(NodeBasicShapes.Rectangle, 0),
                _ => new BasicShape(NodeBasicShapes.Rectangle, CornerRadius),
            },
            Style = new ShapeStyle
            {
                Fill = Color.FromArgb(style.FillColor),
                StrokeColor = Color.FromArgb("#9E9E9E"),
                StrokeWidth = 1,
            },
            Annotations =
            {
                new ShapeAnnotation
                {
                    Content = topic.Title,
                    Style = new TextStyle
                    {
                        FontSize = style.FontSize,
                        Color = Color.FromArgb(style.TextColor),
                    },
                },
            },
        };
    }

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

    private void OnFillSwatchSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is ColorSwatch swatch)
        {
            _viewModel.SelectedFill = swatch.Hex;
        }
    }

    private void OnTextSwatchSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is ColorSwatch swatch)
        {
            _viewModel.SelectedText = swatch.Hex;
        }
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
}
