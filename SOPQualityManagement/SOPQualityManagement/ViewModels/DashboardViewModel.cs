using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using SOPQualityManagement.Controls;
using SOPQualityManagement.Models;
using SOPQualityManagement.Services;
using Syncfusion.Maui.DataGrid;

namespace SOPQualityManagement.ViewModels;

/// <summary>One Dashboard grid row: the SOP's columns and which row actions its status allows.</summary>
public sealed class SopRow
{
    public SopRow(SOPModel sop, SOPService service)
    {
        Sop = sop;
        CanEdit = service.CanPerform(sop, WorkflowAction.Edit);
        CanReview = service.CanPerform(sop, WorkflowAction.Approve);
        CanSign = service.CanPerform(sop, WorkflowAction.Sign);
    }

    public SOPModel Sop { get; }
    public string Id => Sop.Id;
    public string Title => Sop.Title;
    public string Department => Sop.Department;
    public string Owner => Sop.Owner;
    public string VersionLabel => Sop.VersionLabel;
    public SOPStatus Status => Sop.Status;
    public string StatusLabel => Sop.StatusLabel;
    public string LastUpdatedLabel => Sop.LastUpdatedLabel;
    public bool CanEdit { get; }
    public bool CanReview { get; }
    public bool CanSign { get; }
}

public sealed record SummaryCard(string Title, string Value, string Caption, string Icon);

public sealed partial class DashboardViewModel : PageViewModel
{
    public const string AllDepartments = "All Departments";
    public const string AllStatuses = "All Statuses";

    private readonly UploadSOPViewModel _upload;

    public DashboardViewModel(SOPService sops, NavigationService navigation, LayoutState layout, UploadSOPViewModel upload,
        ILogger<DashboardViewModel> logger)
        : base(sops, navigation, layout, logger)
    {
        _upload = upload;
        Sops.Changed += (_, _) => MainThread.BeginInvokeOnMainThread(Rebuild);
    }

    public ObservableCollection<SopRow> Rows { get; } = [];

    [ObservableProperty]
    private SummaryCard? _totalCard;

    [ObservableProperty]
    private SummaryCard? _draftsCard;

    [ObservableProperty]
    private SummaryCard? _pendingCard;

    [ObservableProperty]
    private SummaryCard? _publishedCard;

    public ObservableCollection<string> DepartmentOptions { get; } = [AllDepartments];
    public IReadOnlyList<string> StatusOptions { get; } =
        [AllStatuses, .. Enum.GetValues<SOPStatus>().Select(s => s.ToDisplay())];

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _selectedDepartment = AllDepartments;

    [ObservableProperty]
    private string _selectedStatus = AllStatuses;

    [ObservableProperty]
    private string _resultSummary = string.Empty;

    partial void OnSearchTextChanged(string value) => ApplyFilters();
    partial void OnSelectedDepartmentChanged(string value) => ApplyFilters();
    partial void OnSelectedStatusChanged(string value) => ApplyFilters();

    protected override Task RefreshAsync()
    {
        if (DepartmentOptions.Count == 1)
        {
            foreach (var department in Sops.Departments)
            {
                DepartmentOptions.Add(department);
            }
        }
        if (Sops.LoadNotice is { } notice)
        {
            InfoMessage = notice;
        }
        Rebuild();
        return Task.CompletedTask;
    }

    private void Rebuild()
    {
        var all = Sops.Sops;
        var inReview = all.Count(s => s.Status == SOPStatus.InReview);
        var approved = all.Count(s => s.Status == SOPStatus.Approved);
        TotalCard = new SummaryCard("Total SOPs", all.Count.ToString(), $"{all.Select(s => s.Department).Distinct().Count()} departments", Icons.Description);
        DraftsCard = new SummaryCard("Drafts", all.Count(s => s.Status == SOPStatus.Draft).ToString(),
            $"{all.Count(s => s.Status == SOPStatus.ChangesRequested)} with changes requested", Icons.EditNote);
        PendingCard = new SummaryCard("Pending Approval", Sops.PendingApprovalCount.ToString(), $"{inReview} in review · {approved} to sign", Icons.PendingActions);
        PublishedCard = new SummaryCard("Published", all.Count(s => s.Status == SOPStatus.Published).ToString(), "Controlled and read-only", Icons.VerifiedUser);
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        var text = SearchText.Trim();
        var matches = Sops.Sops.Where(s =>
            (text.Length == 0
             || s.Id.Contains(text, StringComparison.OrdinalIgnoreCase)
             || s.Title.Contains(text, StringComparison.OrdinalIgnoreCase))
            && (SelectedDepartment is null or AllDepartments || s.Department == SelectedDepartment)
            && (SelectedStatus is null or AllStatuses || s.Status.ToDisplay() == SelectedStatus));

        Rows.Clear();
        foreach (var sop in matches)
        {
            Rows.Add(new SopRow(sop, Sops));
        }
        ResultSummary = $"Showing {Rows.Count} of {Sops.Sops.Count} SOP records";
    }

    [RelayCommand]
    private Task CreateNew()
    {
        _upload.Reset();
        return Navigation.GoToAsync(Routes.Upload);
    }

    /// <summary>Opens the screen that matches the SOP's status.</summary>
    [RelayCommand]
    private Task Open(SopRow? row)
    {
        if (row is null)
        {
            return Task.CompletedTask;
        }
        var route = row.Status switch
        {
            SOPStatus.InReview => Routes.Review,
            SOPStatus.Approved => Routes.Publish,
            _ => Routes.Editor
        };
        return OpenAt(row, route);
    }

    [RelayCommand]
    private Task Edit(SopRow? row) => row is { CanEdit: true } ? OpenAt(row, Routes.Editor) : Task.CompletedTask;

    [RelayCommand]
    private Task Review(SopRow? row) => row is { CanReview: true } ? OpenAt(row, Routes.Review) : Task.CompletedTask;

    [RelayCommand]
    private Task Sign(SopRow? row) => row is { CanSign: true } ? OpenAt(row, Routes.Publish) : Task.CompletedTask;

    [RelayCommand]
    private Task Audit(SopRow? row) => row is null ? Task.CompletedTask : OpenAt(row, Routes.Timeline);

    [RelayCommand]
    private Task CellTapped(object? args)
    {
        // Taps on the Actions column are handled by its buttons.
        if (args is DataGridCellTappedEventArgs { RowData: SopRow row } tapped && tapped.Column?.MappingName != "Actions")
        {
            return Open(row);
        }
        return Task.CompletedTask;
    }

    private Task OpenAt(SopRow row, string route)
    {
        Sops.CurrentSop = Sops.Find(row.Id);
        return Navigation.GoToAsync(route);
    }
}
