using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui;
using Microsoft.Maui.Graphics;
using MindMapMaker.Core.Models;
using MindMapMaker.Core.Services;

namespace mind_map_maker.ViewModels;

public sealed record ShapeOption(TopicShape Shape, string Label);

public sealed record SampleOption(string Key, string Name);

public sealed record OutlineRow(string TopicId, string Title, Thickness Indent);

public sealed record ColorSwatch(string Hex)
{
    public Color Color => Color.FromArgb(Hex);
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
        new(TopicShape.RoundedRectangle, "Rounded Rectangle"),
        new(TopicShape.Rectangle, "Rectangle"),
        new(TopicShape.Ellipse, "Ellipse"),
    ];

    private readonly MindMapSessionService _session;
    private Action? _pendingConfirm;

    public MindMapEditorViewModel(MindMapSessionService session)
    {
        _session = session;
        _session.Changed += (_, _) => Refresh();

        if (_session.Active is null)
        {
            _session.OpenSample(SampleMapCatalog.Catalog[0].Key);
        }

        Refresh();
    }

    /// <summary>The model changed. The diagram adapter syncs nodes and connectors.</summary>
    public event EventHandler? DiagramChanged;

    public event EventHandler? ZoomChanged;

    public event EventHandler? FitRequested;

    public event EventHandler? ExportRequested;

    public event EventHandler? TitleFocusRequested;

    public IReadOnlyList<ShapeOption> Shapes => ShapeOptions;

    public IReadOnlyList<int> FontSizes => TopicStyle.FontSizes;

    public IReadOnlyList<ColorSwatch> Palette { get; } =
        TopicStyle.Palette.Select(hex => new ColorSwatch(hex)).ToList();

    public IReadOnlyList<BranchSide> Sides { get; } = [BranchSide.Left, BranchSide.Right, BranchSide.Auto];

    public IReadOnlyList<ConnectorKind> ConnectorKinds { get; } = [ConnectorKind.Straight, ConnectorKind.Orthogonal];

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

    public ConnectorKind SelectedConnectorKind
    {
        get => Document?.ConnectorKind ?? ConnectorKind.Straight;
        set
        {
            if (Document is not null && Document.ConnectorKind != value)
            {
                Document.ConnectorKind = value;
                DiagramChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public ShapeOption? SelectedShape
    {
        get => ShapeOptions.FirstOrDefault(o => o.Shape == SelectedTopic?.Style.Shape);
        set
        {
            if (value is not null)
            {
                ApplyStyle(style => style with { Shape = value.Shape });
            }
        }
    }

    public int SelectedFontSize
    {
        get => SelectedTopic?.Style.FontSize ?? TopicStyle.FontSizes[2];
        set => ApplyStyle(style => style with { FontSize = value });
    }

    public string SelectedFill
    {
        get => SelectedTopic?.Style.FillColor ?? string.Empty;
        set => ApplyStyle(style => style with { FillColor = value });
    }

    public string SelectedText
    {
        get => SelectedTopic?.Style.TextColor ?? string.Empty;
        set => ApplyStyle(style => style with { TextColor = value });
    }

    partial void OnIsTextViewChanged(bool value) => OnPropertyChanged(nameof(IsDiagramView));

    partial void OnSearchTextChanged(string value) => UpdateSearchResults();

    /// <summary>Selection comes from the diagram or from a list. The view model holds the value.</summary>
    public void SelectTopic(string? topicId)
    {
        SelectedTopic = topicId is null || Document is null ? null : Document.Find(topicId);
        RefreshSelection();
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

    private void ApplyStyle(Func<TopicStyle, TopicStyle> change) =>
        RunWithSelection(id => MindMapEditor.SetStyle(Document!, id, change(Document!.Find(id)!.Style)));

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
        OnPropertyChanged(nameof(SelectedShape));
        OnPropertyChanged(nameof(SelectedFontSize));
        OnPropertyChanged(nameof(SelectedFill));
        OnPropertyChanged(nameof(SelectedText));
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        OnPropertyChanged(nameof(ZoomText));
        OnPropertyChanged(nameof(TopicCountText));
        OnPropertyChanged(nameof(SelectionText));
        OnPropertyChanged(nameof(CanUndo));
        OnPropertyChanged(nameof(CanRedo));
        OnPropertyChanged(nameof(SelectedConnectorKind));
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
            Outline.Add(new OutlineRow(topic.Id, topic.Title, new Thickness(depth * 20, 0, 0, 0)));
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
