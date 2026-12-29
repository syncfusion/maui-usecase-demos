using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui;
using Microsoft.Maui.Graphics;
using MindMapMaker.Models;
using MindMapMaker.Services;

namespace mind_map_maker.ViewModels;

public sealed record ShapeOption(TopicShape Shape, string Label);

public sealed record SampleOption(string Key, string Name);

public sealed record OutlineRow(string TopicId, string Title, Thickness Indent, bool IsRoot);

public sealed record LevelOption(int Level, string Name);

public sealed record ZoomOption(double Scale)
{
    public string Text => $"{Scale:P0}";
}

/// <summary>
/// Runs editing commands for the active map and exposes bindable state. The model is the source
/// of truth: every change goes through <see cref="MindMapEditor"/>, then <see cref="DiagramChanged"/>
/// tells the diagram adapter to sync.
/// </summary>
public sealed partial class MindMapEditorViewModel : ObservableObject
{
    public const double ZoomStep = 0.25;

    private static readonly IReadOnlyList<ShapeOption> ShapeOptions =
    [
        new(TopicShape.Ellipse, "Ellipse"),
        new(TopicShape.Rectangle, "Rectangle"),
        new(TopicShape.RoundedRectangle, "Rounded Rectangle"),
        new(TopicShape.Star, "Star"),
        new(TopicShape.Decagon, "Decagon"),
        new(TopicShape.Trapezoid, "Trapezoid"),
    ];

    private readonly MindMapSessionService _session;
    private Action? _pendingConfirm;

    private LevelOption _selectedLevel = new(0, "Root");

    [ObservableProperty]
    private bool _isPropertiesVisible = true;

    [ObservableProperty]
    private bool _isPanTool;

    [ObservableProperty]
    private bool _isTopicEditOpen;

    public MindMapEditorViewModel(MindMapSessionService session)
    {
        _session = session;
        _session.Changed += (_, _) => Refresh();

        if (_session.Active is null)
        {
            _session.OpenSample(SampleMapCatalog.Catalog[0].Key);
            // Start with the root topic only; its branches expand from the diagram or the outline.
            MindMapEditor.Collapse(_session.Active!, _session.Active!.RootId);
        }

        Refresh();
    }

    /// <summary>The model changed. The diagram adapter syncs nodes and connectors.</summary>
    public event EventHandler? DiagramChanged;

    public event EventHandler? ZoomChanged;

    public event EventHandler? FitRequested;

    public event EventHandler? ExportRequested;

    public event EventHandler? TitleFocusRequested;

    /// <summary>The selection changed. The diagram adapter refreshes the branch buttons around the root.</summary>
    public event EventHandler? SelectionUpdated;

    public IReadOnlyList<ShapeOption> Shapes => ShapeOptions;

    public IReadOnlyList<string> FontFamilies { get; } =
        ["Arial", "Aharoni", "Bell MT", "Fantasy", "Times New Roman", "Segoe UI", "Verdana"];

    public IReadOnlyList<StrokePattern> StrokePatterns { get; } = Enum.GetValues<StrokePattern>();

    public IReadOnlyList<LevelOption> LevelOptions { get; } =
    [
        new(0, "Root"),
        new(1, "Level 1"),
        new(2, "Level 2"),
        new(3, "Level 3"),
        new(4, "Level 4"),
        new(5, "Level 5"),
    ];

    public IReadOnlyList<ZoomOption> ZoomOptions { get; } =
        new double[] { 0.5, 1.0, 2.0 }.Select(scale => new ZoomOption(scale)).ToList();

    public ObservableCollection<MindMapDocument> SessionMaps { get; } = [];

    public ObservableCollection<OutlineRow> Outline { get; } = [];

    public ObservableCollection<MindMapTopic> SearchResults { get; } = [];

    public ObservableCollection<SampleOption> SampleMaps { get; } =
        new(SampleMapCatalog.Catalog.Select(s => new SampleOption(s.Key, s.Name)));

    [ObservableProperty]
    private MindMapDocument? _document;

    [ObservableProperty]
    private MindMapTopic? _selectedTopic;

    [ObservableProperty]
    private bool _isTextView;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isNewMapOpen;

    [ObservableProperty]
    private bool _isSamplesOpen;

    [ObservableProperty]
    private bool _isExportOpen;

    [ObservableProperty]
    private bool _isConfirmOpen;

    [ObservableProperty]
    private bool _isMobileLayout;

    [ObservableProperty]
    private bool _isStyleSheetOpen;

    [ObservableProperty]
    private bool _isMobileMenuOpen;

    public bool IsDesktopLayout => !IsMobileLayout;

    public bool IsPropertiesPanelVisible => IsMobileLayout || IsPropertiesVisible;

    partial void OnIsMobileLayoutChanged(bool value)
    {
        OnPropertyChanged(nameof(IsDesktopLayout));
        OnPropertyChanged(nameof(IsPropertiesPanelVisible));
    }

    partial void OnIsPropertiesVisibleChanged(bool value) => OnPropertyChanged(nameof(IsPropertiesPanelVisible));

    [ObservableProperty]
    private bool _isExporting;

    [ObservableProperty]
    private string _confirmMessage = string.Empty;

    [ObservableProperty]
    private string _newMapName = string.Empty;

    [ObservableProperty]
    private string _newMapTitle = string.Empty;

    [ObservableProperty]
    private string _newMapError = string.Empty;

    public bool IsDiagramView => !IsTextView;

    public string MapTitle => Document?.Name is { Length: > 0 } name ? name : "Untitled Diagram";

    public bool IsRootSelected => Document is not null && SelectedTopic?.Id == Document.RootId;

    public bool HasSelection => SelectedTopic is not null;

    public bool HasNonCentralSelection => SelectedTopic is not null && Document is not null && !Document.IsCentral(SelectedTopic);

    public bool IsMainSelected => SelectedTopic is not null && Document is not null && SelectedTopic.ParentId == Document.RootId;

    public bool CanUndo => Document?.History.CanUndo == true;

    public bool CanRedo => Document?.History.CanRedo == true;

    public bool HasSearchText => !string.IsNullOrWhiteSpace(SearchText);

    public bool HasNoSearchResults => HasSearchText && SearchResults.Count == 0;

    public string ZoomText => Document is null ? string.Empty : $"{Document.ZoomLevel:P0}";

    public string TopicCountText => Document is null ? string.Empty : $"{Document.Topics.Count} topics";

    public string SelectionText => SelectedTopic?.Title ?? "Map summary";

    public string SelectedTitle
    {
        get => SelectedTopic?.Title ?? string.Empty;
        set => CommitTitle(value);
    }

    public BranchSide SelectedSide
    {
        get => SelectedTopic?.Side ?? BranchSide.Right;
        set => RunWithSelection(id => MindMapEditor.SetSide(Document!, id, value));
    }

    /// <summary>The hierarchy level whose style the Properties panel edits.</summary>
    public LevelOption SelectedLevel
    {
        get => _selectedLevel;
        set
        {
            if (value is not null && SetProperty(ref _selectedLevel, value))
            {
                RefreshStyleProperties();
            }
        }
    }

    private TopicStyle LevelStyle => Document is null
        ? TopicStyle.ForLevel(SelectedLevel.Level)
        : Document.StyleForLevel(SelectedLevel.Level);

    public ShapeOption? SelectedShape
    {
        get => ShapeOptions.FirstOrDefault(o => o.Shape == LevelStyle.Shape);
        set
        {
            if (value is not null)
            {
                ApplyLevelStyle(style => style with { Shape = value.Shape });
            }
        }
    }

    public Color FillColorValue
    {
        get => Color.FromArgb(LevelStyle.FillColor);
        set => ApplyLevelStyle(style => style with { FillColor = value.ToArgbHex() });
    }

    public Color StrokeColorValue
    {
        get => Color.FromArgb(LevelStyle.StrokeColor);
        set => ApplyLevelStyle(style => style with { StrokeColor = value.ToArgbHex() });
    }

    public StrokePattern SelectedStrokePattern
    {
        get => LevelStyle.StrokePattern;
        set => ApplyLevelStyle(style => style with { StrokePattern = value });
    }

    public double StrokeThickness
    {
        get => LevelStyle.StrokeThickness;
        set
        {
            if (value >= 0)
            {
                ApplyLevelStyle(style => style with { StrokeThickness = value });
            }
        }
    }

    public double NodeOpacity
    {
        get => LevelStyle.Opacity;
        set => ApplyLevelStyle(style => style with { Opacity = Math.Clamp(value, 0, 1) });
    }

    public string NodeOpacityText => $"{Math.Round(NodeOpacity * 100):0}%";

    public Color TextColorValue
    {
        get => Color.FromArgb(LevelStyle.TextColor);
        set => ApplyLevelStyle(style => style with { TextColor = value.ToArgbHex() });
    }

    public double TextOpacity
    {
        get => LevelStyle.TextOpacity;
        set => ApplyLevelStyle(style => style with { TextOpacity = Math.Clamp(value, 0, 1) });
    }

    public string TextOpacityText => $"{Math.Round(TextOpacity * 100):0}";

    public string FontFamily
    {
        get => LevelStyle.FontFamily;
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                ApplyLevelStyle(style => style with { FontFamily = value });
            }
        }
    }

    public double FontSize
    {
        get => LevelStyle.FontSize;
        set
        {
            if (value is >= 6 and <= 72)
            {
                ApplyLevelStyle(style => style with { FontSize = (int)Math.Round(value) });
            }
        }
    }

    public bool IsBold => LevelStyle.IsBold;

    public bool IsItalic => LevelStyle.IsItalic;

    public bool IsUnderline => LevelStyle.IsUnderline;

    [RelayCommand]
    private void ToggleBold() => ApplyLevelStyle(style => style with { IsBold = !style.IsBold });

    [RelayCommand]
    private void ToggleItalic() => ApplyLevelStyle(style => style with { IsItalic = !style.IsItalic });

    [RelayCommand]
    private void ToggleUnderline() => ApplyLevelStyle(style => style with { IsUnderline = !style.IsUnderline });

    public bool IsBezierConnector
    {
        get => Document?.ConnectorKind == ConnectorKind.Bezier;
        set
        {
            if (value)
            {
                ChangeDocument(d => d.ConnectorKind = ConnectorKind.Bezier);
            }
        }
    }

    public bool IsStraightConnector
    {
        get => Document?.ConnectorKind == ConnectorKind.Straight;
        set
        {
            if (value)
            {
                ChangeDocument(d => d.ConnectorKind = ConnectorKind.Straight);
            }
        }
    }

    public bool IsHorizontalOrientation
    {
        get => Document?.Orientation == MapOrientation.Horizontal;
        set
        {
            if (value)
            {
                ChangeDocument(d => d.Orientation = MapOrientation.Horizontal);
            }
        }
    }

    public bool IsVerticalOrientation
    {
        get => Document?.Orientation == MapOrientation.Vertical;
        set
        {
            if (value)
            {
                ChangeDocument(d => d.Orientation = MapOrientation.Vertical);
            }
        }
    }

    public MapLayoutStyle LayoutStyle => Document?.LayoutStyle ?? MapLayoutStyle.Balanced;

    public Brush BalancedBorder => StyleBorder(MapLayoutStyle.Balanced);

    public Brush RightBorder => StyleBorder(MapLayoutStyle.Right);

    public Brush LeftBorder => StyleBorder(MapLayoutStyle.Left);

    public Brush CompactBorder => StyleBorder(MapLayoutStyle.Compact);

    private Brush StyleBorder(MapLayoutStyle style) =>
        new SolidColorBrush(LayoutStyle == style ? Color.FromArgb("#0668D9") : Color.FromArgb("#D0D0D0"));

    public bool IsExpandable
    {
        get => Document?.IsExpandable == true;
        set => ChangeDocument(d => d.IsExpandable = value);
    }

    public double HorizontalSpacing
    {
        get => Document?.HorizontalSpacing ?? 0;
        set => ChangeSpacing(value, d => d.HorizontalSpacing = value);
    }

    public double VerticalSpacing
    {
        get => Document?.VerticalSpacing ?? 0;
        set => ChangeSpacing(value, d => d.VerticalSpacing = value);
    }

    public ZoomOption? SelectedZoom
    {
        get => ZoomOptions.FirstOrDefault(z => Math.Abs(z.Scale - (Document?.ZoomLevel ?? 1)) < 0.001);
        set
        {
            if (value is not null && Document is not null && Math.Abs(value.Scale - Document.ZoomLevel) >= 0.001)
            {
                Document.SetZoom(value.Scale);
                ZoomChanged?.Invoke(this, EventArgs.Empty);
                RefreshStatus();
            }
        }
    }

    public bool IsSelectionTool => !IsPanTool;

    public Color SelectToolFill => Color.FromArgb("#046AE5");

    public Color SelectToolText => Colors.White;

    public Color PanToolFill => Color.FromArgb("#046AE5");

    public Color PanToolText => Colors.White;

    public string DiagramViewMark => IsTextView ? string.Empty : "✓";

    public string TextViewMark => IsTextView ? "✓" : string.Empty;

    public IReadOnlyList<MapLayoutStyle> ArrangementOptions { get; } = Enum.GetValues<MapLayoutStyle>();

    public MapLayoutStyle ArrangementStyle
    {
        get => LayoutStyle;
        set
        {
            if (Document is not null && Document.LayoutStyle != value)
            {
                ChangeDocument(d => d.LayoutStyle = value);
            }
        }
    }

    partial void OnIsPanToolChanged(bool value)
    {
        OnPropertyChanged(nameof(IsSelectionTool));
        OnPropertyChanged(nameof(SelectToolFill));
        OnPropertyChanged(nameof(SelectToolText));
        OnPropertyChanged(nameof(PanToolFill));
        OnPropertyChanged(nameof(PanToolText));
    }

    partial void OnIsTextViewChanged(bool value)
    {
        OnPropertyChanged(nameof(IsDiagramView));
        OnPropertyChanged(nameof(DiagramViewMark));
        OnPropertyChanged(nameof(TextViewMark));
    }

    [RelayCommand]
    private void ShowDiagramView()
    {
        IsTextView = false;
        IsMobileMenuOpen = false;
    }

    [RelayCommand]
    private void ShowTextView()
    {
        IsTextView = true;
        IsMobileMenuOpen = false;
    }

    /// <summary>Returns the window to its starting arrangement: Properties shown, diagram view, 100% zoom.</summary>
    [RelayCommand]
    private void ResetWorkspaceLayout()
    {
        IsPropertiesVisible = true;
        IsTextView = false;
        IsPanTool = false;
        if (Document is not null && Math.Abs(Document.ZoomLevel - 1) >= 0.001)
        {
            Document.SetZoom(1);
            ZoomChanged?.Invoke(this, EventArgs.Empty);
            RefreshStatus();
        }
    }

    [RelayCommand]
    private void SelectTool() => IsPanTool = false;

    [RelayCommand]
    private void PanTool() => IsPanTool = true;

    [RelayCommand]
    private void ToggleProperties() => IsPropertiesVisible = !IsPropertiesVisible;

    [RelayCommand]
    private void OpenStyleSheet() => IsStyleSheetOpen = true;

    [RelayCommand]
    private void CloseStyleSheet() => IsStyleSheetOpen = false;

    [RelayCommand]
    private void OpenMobileMenu() => IsMobileMenuOpen = true;

    [RelayCommand]
    private void SelectLayoutStyle(MapLayoutStyle style) => ChangeDocument(d => d.LayoutStyle = style);

    [RelayCommand]
    private void OpenTopicEdit()
    {
        if (HasSelection)
        {
            IsTopicEditOpen = true;
        }
    }

    [RelayCommand]
    private void CloseTopicEdit() => IsTopicEditOpen = false;


    partial void OnSearchTextChanged(string value) => UpdateSearchResults();

    /// <summary>Selection comes from the diagram or from a list. The view model holds the value.</summary>
    public void SelectTopic(string? topicId)
    {
        SelectedTopic = topicId is null || Document is null ? null : Document.Find(topicId);
        if (SelectedTopic is not null)
        {
            SelectedLevel = LevelOptions[Math.Min(Document!.LevelOf(SelectedTopic), LevelOptions.Count - 1)];
        }

        RefreshSelection();
        SelectionUpdated?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Adds a subtopic under a topic and selects it. Used by the diagram's add handle.</summary>
    public void AddChild(string topicId)
    {
        SelectTopic(topicId);
        AddSubtopic();
    }

    /// <summary>Deletes a topic and its branch, with the usual confirmation. Used by the diagram's delete handle.</summary>
    public void DeleteTopicById(string topicId)
    {
        SelectTopic(topicId);
        DeleteSelected();
    }

    /// <summary>Adds a main topic on the given side of the central topic, from the root's add handles.</summary>
    public void AddBranch(BranchSide side) => Execute(() =>
    {
        var topic = MindMapEditor.AddMainTopic(Document!, "New topic", side);
        SelectTopic(topic.Id);
        TitleFocusRequested?.Invoke(this, EventArgs.Empty);
    }, "Branch added.");

    /// <summary>Sets a topic's title from the diagram or the outline. A blank title is rejected and the old one kept.</summary>
    public void RenameTopic(string topicId, string title)
    {
        SelectTopic(topicId);
        CommitTitle(title);
    }

    /// <summary>Expands or collapses a topic from its indicator on the diagram. Children stay in the model.</summary>
    public void ToggleExpand(string topicId)
    {
        var topic = Document?.Find(topicId);
        if (topic is null)
        {
            return;
        }

        Execute(() =>
        {
            if (topic.IsExpanded)
            {
                MindMapEditor.Collapse(Document!, topicId);
            }
            else
            {
                MindMapEditor.Expand(Document!, topicId);
            }
        });
    }

    [RelayCommand]
    private void AddTopic() => Execute(() =>
    {
        var topic = MindMapEditor.AddMainTopic(Document!, "New topic");
        SelectTopic(topic.Id);
        TitleFocusRequested?.Invoke(this, EventArgs.Empty);
    }, "Topic added.");

    [RelayCommand]
    private void AddSubtopic() => RunWithSelection(id =>
    {
        var topic = MindMapEditor.AddSubtopic(Document!, id, "New subtopic");
        SelectTopic(topic.Id);
        TitleFocusRequested?.Invoke(this, EventArgs.Empty);
    }, "Subtopic added.");

    [RelayCommand]
    private void AddSibling() => RunWithSelection(id =>
    {
        var topic = MindMapEditor.AddSibling(Document!, id, "New topic");
        SelectTopic(topic.Id);
        TitleFocusRequested?.Invoke(this, EventArgs.Empty);
    }, "Sibling added.");

    [RelayCommand]
    private void DeleteSelected()
    {
        if (SelectedTopic is null || Document is null)
        {
            return;
        }

        var id = SelectedTopic.Id;
        var descendants = Document.Descendants(id).Count();
        if (descendants == 0)
        {
            DeleteTopic(id);
            return;
        }

        ConfirmMessage = $"Delete \"{SelectedTopic.Title}\" and its {descendants} subtopic(s)? You can undo this.";
        _pendingConfirm = () => DeleteTopic(id);
        IsConfirmOpen = true;
    }

    [RelayCommand]
    private void Undo() => Execute(() =>
    {
        Document!.History.Undo(Document);
        KeepSelectionIfPresent();
    }, "Undone.");

    [RelayCommand]
    private void Redo() => Execute(() =>
    {
        Document!.History.Redo(Document);
        KeepSelectionIfPresent();
    }, "Redone.");

    [RelayCommand]
    private void MoveUp() => RunWithSelection(id => MindMapEditor.Move(Document!, id, -1));

    [RelayCommand]
    private void MoveDown() => RunWithSelection(id => MindMapEditor.Move(Document!, id, 1));

    [RelayCommand]
    private void ExpandSelected() => RunWithSelection(id => MindMapEditor.Expand(Document!, id));

    [RelayCommand]
    private void CollapseSelected() => RunWithSelection(id =>
    {
        MindMapEditor.Collapse(Document!, id);
        KeepSelectionIfPresent();
    });

    [RelayCommand]
    private void ExpandAll() => Execute(() => MindMapEditor.ExpandAll(Document!));

    [RelayCommand]
    private void CollapseAll() => Execute(() =>
    {
        MindMapEditor.CollapseAll(Document!);
        KeepSelectionIfPresent();
    });

    [RelayCommand]
    private void ZoomIn()
    {
        Document?.SetZoom(Document.ZoomLevel + ZoomStep);
        ZoomChanged?.Invoke(this, EventArgs.Empty);
        RefreshStatus();
    }

    [RelayCommand]
    private void ZoomOut()
    {
        Document?.SetZoom(Document.ZoomLevel - ZoomStep);
        ZoomChanged?.Invoke(this, EventArgs.Empty);
        RefreshStatus();
    }

    [RelayCommand]
    private void FitToScreen()
    {
        // Fit sets the view. Later zoom steps start from the fitted view (zoom 100%).
        Document?.SetZoom(1.0);
        FitRequested?.Invoke(this, EventArgs.Empty);
        RefreshStatus();
    }

    [RelayCommand]
    private void OpenNewMap()
    {
        NewMapName = string.Empty;
        NewMapTitle = string.Empty;
        NewMapError = string.Empty;
        IsNewMapOpen = true;
    }

    [RelayCommand]
    private void CreateMap()
    {
        try
        {
            _session.CreateMap(NewMapName, NewMapTitle);
            IsNewMapOpen = false;
            StatusMessage = "New mind map created.";
        }
        catch (ArgumentException ex)
        {
            NewMapError = ex.Message;
        }
    }

    [RelayCommand]
    private void CancelNewMap() => IsNewMapOpen = false;

    [RelayCommand]
    private void OpenSamples() => IsSamplesOpen = true;

    [RelayCommand]
    private void OpenSample(SampleOption? sample)
    {
        if (sample is null)
        {
            return;
        }

        _session.OpenSample(sample.Key);
        IsSamplesOpen = false;
        StatusMessage = $"Opened a copy of {sample.Name}.";
    }

    [RelayCommand]
    private void CloseSamples() => IsSamplesOpen = false;

    [RelayCommand]
    private void DeleteMap()
    {
        if (Document is null)
        {
            return;
        }

        var map = Document;
        ConfirmMessage = $"Delete the map \"{map.Name}\"? Its undo history is removed too.";
        _pendingConfirm = () =>
        {
            _session.Delete(map);
            StatusMessage = "Map deleted.";
        };
        IsConfirmOpen = true;
    }

    [RelayCommand]
    private void ConfirmAction()
    {
        var action = _pendingConfirm;
        _pendingConfirm = null;
        IsConfirmOpen = false;
        action?.Invoke();
    }

    [RelayCommand]
    private void CancelConfirm()
    {
        _pendingConfirm = null;
        IsConfirmOpen = false;
    }

    [RelayCommand]
    private void OpenExport() => IsExportOpen = true;

    [RelayCommand]
    private void CloseExport() => IsExportOpen = false;

    [RelayCommand]
    private void ExportPng()
    {
        IsExportOpen = false;
        ExportRequested?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void ActivateMap(MindMapDocument? map)
    {
        if (map is not null && map != Document)
        {
            _session.Activate(map);
        }
    }

    [RelayCommand]
    private void ShowTopic(OutlineRow? row)
    {
        if (row is not null)
        {
            SelectTopic(row.TopicId);
        }
    }

    [RelayCommand]
    private void ShowSearchResult(MindMapTopic? topic)
    {
        if (topic is null || Document is null)
        {
            return;
        }

        MindMapEditor.Reveal(Document, topic.Id);
        IsTextView = false;
        SelectTopic(topic.Id);
        DiagramChanged?.Invoke(this, EventArgs.Empty);
    }

    private void CommitTitle(string value)
    {
        if (SelectedTopic is null || Document is null)
        {
            return;
        }

        try
        {
            MindMapEditor.SetTitle(Document, SelectedTopic.Id, value);
            Refresh();
        }
        catch (ArgumentException)
        {
            StatusMessage = "A topic title cannot be blank. The previous title was restored.";
            OnPropertyChanged(nameof(SelectedTitle));
        }
    }

    private void ApplyLevelStyle(Func<TopicStyle, TopicStyle> change)
    {
        var document = Document;
        if (document is null)
        {
            return;
        }

        var level = SelectedLevel.Level;
        Execute(() => MindMapEditor.SetLevelStyle(document, level, change));
        DiagramChanged?.Invoke(this, EventArgs.Empty);
    }

    private void ChangeDocument(Action<MindMapDocument> change)
    {
        if (Document is null)
        {
            return;
        }

        change(Document);
        RefreshStatus();
        DiagramChanged?.Invoke(this, EventArgs.Empty);
    }

    private void ChangeSpacing(double value, Action<MindMapDocument> change)
    {
        if (Document is null)
        {
            return;
        }

        if (double.IsNaN(value) || value < 0)
        {
            StatusMessage = "Spacing must be 0 or more.";
            RefreshStatus();
            return;
        }

        ChangeDocument(change);
    }

    /// <summary>Raised when a row's context menu asks to rename its topic. The view asks for the new title.</summary>
    public event EventHandler<OutlineRow>? RowRenameRequested;

    [RelayCommand]
    private void AddRowChild(OutlineRow? row)
    {
        if (row is null)
        {
            return;
        }

        AddChild(row.TopicId);

        // Ask for the new topic's name straight away.
        var added = Outline.FirstOrDefault(r => r.TopicId == SelectedTopic?.Id);
        if (added is not null)
        {
            RowRenameRequested?.Invoke(this, added);
        }
    }

    [RelayCommand]
    private void RenameRow(OutlineRow? row)
    {
        if (row is not null)
        {
            RowRenameRequested?.Invoke(this, row);
        }
    }

    /// <summary>Deletes the topic on one outline row. The central topic is kept.</summary>
    [RelayCommand]
    private void DeleteRow(OutlineRow? row)
    {
        if (row is null)
        {
            return;
        }

        SelectTopic(row.TopicId);
        if (SelectedTopic is null || Document is null || Document.IsCentral(SelectedTopic))
        {
            StatusMessage = "The central topic cannot be deleted.";
            return;
        }

        DeleteSelected();
    }

    private void DeleteTopic(string id)
    {
        Execute(() =>
        {
            var removed = MindMapEditor.Delete(Document!, id);
            SelectTopic(null);
            StatusMessage = removed == 1 ? "Topic deleted." : $"{removed} topics deleted.";
        });
    }

    private void RunWithSelection(Action<string> action, string? message = null)
    {
        var id = SelectedTopic?.Id;
        if (id is null || Document is null)
        {
            return;
        }

        Execute(() => action(id), message);
    }

    /// <summary>Runs a command, reports a user-facing error, then refreshes every bound view.</summary>
    private void Execute(Action command, string? message = null)
    {
        if (Document is null)
        {
            return;
        }

        try
        {
            command();
            StatusMessage = message ?? string.Empty;
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
        {
            StatusMessage = ex.Message;
        }

        Refresh();
    }

    private void KeepSelectionIfPresent()
    {
        var id = SelectedTopic?.Id;
        SelectTopic(id is not null && Document?.Find(id) is not null ? id : null);
    }

    private void Refresh()
    {
        Document = _session.Active;
        RebuildSessionMaps();
        RebuildOutline();
        UpdateSearchResults();
        RefreshSelection();
        DiagramChanged?.Invoke(this, EventArgs.Empty);
    }

    private void RefreshSelection()
    {
        SelectedTopic = SelectedTopic is null || Document is null ? null : Document.Find(SelectedTopic.Id);
        OnPropertyChanged(nameof(HasSelection));
        OnPropertyChanged(nameof(HasNonCentralSelection));
        OnPropertyChanged(nameof(IsMainSelected));
        OnPropertyChanged(nameof(SelectionText));
        OnPropertyChanged(nameof(SelectedTitle));
        OnPropertyChanged(nameof(SelectedSide));
        OnPropertyChanged(nameof(IsRootSelected));
        RefreshStyleProperties();
        RefreshStatus();
    }

    private void RefreshStyleProperties()
    {
        OnPropertyChanged(nameof(SelectedShape));
        OnPropertyChanged(nameof(FillColorValue));
        OnPropertyChanged(nameof(StrokeColorValue));
        OnPropertyChanged(nameof(SelectedStrokePattern));
        OnPropertyChanged(nameof(StrokeThickness));
        OnPropertyChanged(nameof(NodeOpacity));
        OnPropertyChanged(nameof(NodeOpacityText));
        OnPropertyChanged(nameof(TextColorValue));
        OnPropertyChanged(nameof(TextOpacity));
        OnPropertyChanged(nameof(TextOpacityText));
        OnPropertyChanged(nameof(FontFamily));
        OnPropertyChanged(nameof(FontSize));
        OnPropertyChanged(nameof(IsBold));
        OnPropertyChanged(nameof(IsItalic));
        OnPropertyChanged(nameof(IsUnderline));
    }

    private void RefreshDocumentSettings()
    {
        OnPropertyChanged(nameof(IsBezierConnector));
        OnPropertyChanged(nameof(IsStraightConnector));
        OnPropertyChanged(nameof(IsHorizontalOrientation));
        OnPropertyChanged(nameof(IsVerticalOrientation));
        OnPropertyChanged(nameof(LayoutStyle));
        OnPropertyChanged(nameof(BalancedBorder));
        OnPropertyChanged(nameof(RightBorder));
        OnPropertyChanged(nameof(LeftBorder));
        OnPropertyChanged(nameof(CompactBorder));
        OnPropertyChanged(nameof(IsExpandable));
        OnPropertyChanged(nameof(HorizontalSpacing));
        OnPropertyChanged(nameof(VerticalSpacing));
    }

    private void RefreshStatus()
    {
        OnPropertyChanged(nameof(ZoomText));
        OnPropertyChanged(nameof(TopicCountText));
        OnPropertyChanged(nameof(SelectionText));
        OnPropertyChanged(nameof(CanUndo));
        OnPropertyChanged(nameof(CanRedo));
        OnPropertyChanged(nameof(SelectedZoom));
        OnPropertyChanged(nameof(MapTitle));
        RefreshDocumentSettings();
    }

    private void UpdateSearchResults()
    {
        SearchResults.Clear();
        if (Document is not null)
        {
            foreach (var topic in MindMapQueries.Search(Document, SearchText))
            {
                SearchResults.Add(topic);
            }
        }

        OnPropertyChanged(nameof(HasSearchText));
        OnPropertyChanged(nameof(HasNoSearchResults));
    }

    private void RebuildOutline()
    {
        Outline.Clear();
        if (Document is null)
        {
            return;
        }

        foreach (var (topic, depth) in MindMapQueries.Outline(Document))
        {
            Outline.Add(new OutlineRow(topic.Id, topic.Title, new Thickness(depth * 20, 0, 0, 0), topic.Id == Document.RootId));
        }
    }

    private void RebuildSessionMaps()
    {
        SessionMaps.Clear();
        foreach (var map in _session.Maps)
        {
            SessionMaps.Add(map);
        }
    }
}
