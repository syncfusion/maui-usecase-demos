using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using SOPQualityManagement.Models;
using SOPQualityManagement.Services;

namespace SOPQualityManagement.ViewModels;

/// <summary>Review &amp; Approval: compares the revisions, collects comments and records the decision.</summary>
public sealed partial class ReviewViewModel : PageViewModel
{
    public const string CommentRequiredMessage = "A review comment is required to request changes.";

    public ReviewViewModel(SOPService sops, NavigationService navigation, LayoutState layout, ILogger<ReviewViewModel> logger)
        : base(sops, navigation, layout, logger)
    {
        Sops.Changed += (_, _) => MainThread.BeginInvokeOnMainThread(() => _ = RunAsync(RefreshAsync));
    }

    public ObservableCollection<SOPModel> PickerSops { get; } = [];
    public ObservableCollection<ComparisonSection> PreviousSections { get; } = [];
    public ObservableCollection<ComparisonSection> CurrentSections { get; } = [];
    public ObservableCollection<ReviewCommentModel> Comments { get; } = [];
    public ObservableCollection<ReviewCommentModel> Decisions { get; } = [];

    [ObservableProperty]
    private SOPModel? _sop;

    [ObservableProperty]
    private SOPModel? _selectedPickerSop;

    [ObservableProperty]
    private bool _hasPrevious;

    [ObservableProperty]
    private string _baselineLabel = string.Empty;

    [ObservableProperty]
    private string _currentLabel = string.Empty;

    [ObservableProperty]
    private bool _isCommentOpen;

    [ObservableProperty]
    private bool _isChangesOpen;

    [ObservableProperty]
    private bool _isApproveOpen;

    [ObservableProperty]
    private string _popupText = string.Empty;

    [ObservableProperty]
    private string? _popupError;

    public bool HasSop => Sop is not null;
    public bool HasNoSop => Sop is null;
    public bool NoPrevious => !HasPrevious;
    public string Title => Sop?.Title ?? string.Empty;
    public string SopId => Sop?.Id ?? string.Empty;
    public string Department => Sop?.Department ?? string.Empty;
    public string VersionLabel => Sop?.VersionLabel ?? string.Empty;
    public SOPStatus Status => Sop?.Status ?? SOPStatus.Draft;
    public string Reviewer => Sop?.Reviewer ?? "Not assigned";
    public string AssignedLabel => Sop?.ReviewAssignedOn is { } d ? d.ToLocalTime().ToString("yyyy-MM-dd") : "—";
    public bool CanDecide => Sop is { Status: SOPStatus.InReview } s && SOPService.ValidateContent(s.ContentHtml);

    public string ApprovalStatus => Sop?.Status switch
    {
        SOPStatus.InReview => "Pending approval",
        SOPStatus.ChangesRequested => "Changes requested",
        SOPStatus.Approved or SOPStatus.Published => $"Approved by {Sop.ApprovedBy} on {Sop.ApprovedOn?.ToLocalTime():yyyy-MM-dd}",
        _ => "Not submitted for review"
    };

    public string DecisionDisabledReason => Sop switch
    {
        null => string.Empty,
        { Status: not SOPStatus.InReview } s => $"Review actions are available only while the SOP is In Review (now {s.Status.ToDisplay()}).",
        var s when !SOPService.ValidateContent(s.ContentHtml) => "This SOP has no content and cannot be approved.",
        _ => string.Empty
    };

    public bool HasDecisionDisabledReason => DecisionDisabledReason.Length > 0;
    public bool CanSign => Sop?.Status == SOPStatus.Approved;

    protected override Task RefreshAsync()
    {
        PickerSops.Clear();
        foreach (var s in Sops.Sops.Where(s => s.Status == SOPStatus.InReview))
        {
            PickerSops.Add(s);
        }

        Sop = Sops.CurrentSop;
        PreviousSections.Clear();
        CurrentSections.Clear();
        Comments.Clear();
        Decisions.Clear();
        if (Sop is { } sop)
        {
            var comparison = Sops.GetComparison(sop);
            HasPrevious = comparison.HasPrevious;
            foreach (var s in comparison.Previous)
            {
                PreviousSections.Add(s);
            }
            foreach (var s in comparison.Current)
            {
                CurrentSections.Add(s);
            }
            var previous = Sops.GetPreviousRevision(sop);
            BaselineLabel = previous is null ? string.Empty : $"{previous.VersionLabel} ({previous.Status.ToDisplay()})";
            CurrentLabel = $"{sop.VersionLabel} ({sop.Status.ToDisplay()})";
            foreach (var c in Sops.GetComments(sop.Id))
            {
                Comments.Add(c);
            }
            foreach (var d in Sops.GetDecisions(sop.Id))
            {
                Decisions.Add(d);
            }
        }
        return Task.CompletedTask;
    }

    partial void OnSopChanged(SOPModel? value)
    {
        foreach (var name in new[]
        {
            nameof(HasSop), nameof(HasNoSop), nameof(Title), nameof(SopId), nameof(Department), nameof(VersionLabel), nameof(Status),
            nameof(Reviewer), nameof(AssignedLabel), nameof(CanDecide), nameof(ApprovalStatus), nameof(DecisionDisabledReason),
            nameof(HasDecisionDisabledReason), nameof(CanSign)
        })
        {
            OnPropertyChanged(name);
        }
    }

    partial void OnHasPreviousChanged(bool value) => OnPropertyChanged(nameof(NoPrevious));

    partial void OnSelectedPickerSopChanged(SOPModel? value)
    {
        if (value is not null)
        {
            Sops.CurrentSop = value;
        }
    }

    private void OpenPopup(bool comment, bool changes, bool approve)
    {
        PopupText = string.Empty;
        PopupError = null;
        IsCommentOpen = comment;
        IsChangesOpen = changes;
        IsApproveOpen = approve;
    }

    [RelayCommand]
    private void OpenComment() => OpenPopup(true, false, false);

    [RelayCommand]
    private void OpenChanges() => OpenPopup(false, true, false);

    [RelayCommand]
    private void OpenApprove() => OpenPopup(false, false, true);

    [RelayCommand]
    private void ClosePopups() => OpenPopup(false, false, false);

    [RelayCommand]
    private Task SaveComment() => RunAsync(async () =>
    {
        if (Sop is null)
        {
            return;
        }
        if (string.IsNullOrWhiteSpace(PopupText))
        {
            PopupError = "Enter a comment before saving.";
            return;
        }
        var result = await Sops.AddCommentAsync(Sop.Id, PopupText);
        if (!result.Success)
        {
            PopupError = result.Message;
            return;
        }
        ClosePopups();
        Show(result);
    });

    [RelayCommand]
    private Task ConfirmRequestChanges() => RunAsync(async () =>
    {
        if (Sop is null)
        {
            return;
        }
        if (string.IsNullOrWhiteSpace(PopupText))
        {
            PopupError = CommentRequiredMessage;
            return;
        }
        var result = await Sops.RequestChangesAsync(Sop.Id, PopupText);
        if (!result.Success)
        {
            PopupError = result.Message;
            return;
        }
        ClosePopups();
        Show(result);
    });

    [RelayCommand]
    private Task ConfirmApprove() => RunAsync(async () =>
    {
        if (Sop is null)
        {
            return;
        }
        var result = await Sops.ApproveAsync(Sop.Id);
        ClosePopups();
        Show(result);
        if (result.Success)
        {
            await Navigation.GoToAsync(Routes.Publish);
        }
    });

    [RelayCommand]
    private Task EditSop() => Navigation.GoToAsync(Routes.Editor);

    [RelayCommand]
    private Task SignAndPublish() => Navigation.GoToAsync(Routes.Publish);
}
