using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using SOPQualityManagement.Models;
using SOPQualityManagement.Services;

namespace SOPQualityManagement.ViewModels;

/// <summary>Sign &amp; Publish: captures the demonstration signature and effective date, then publishes an Approved SOP.</summary>
public sealed partial class PublishViewModel : PageViewModel
{
    public const string NoSignatureMessage = "Sign in the signature box before publishing.";
    public const string NoDateMessage = "Select an effective date.";
    public const string NotApprovedMessage = "Only approved SOPs can be published.";

    private string? _bannerSopId;

    public PublishViewModel(SOPService sops, NavigationService navigation, LayoutState layout, ILogger<PublishViewModel> logger)
        : base(sops, navigation, layout, logger)
    {
        Sops.Changed += (_, _) => MainThread.BeginInvokeOnMainThread(() => _ = RunAsync(RefreshAsync));
    }

    /// <summary>Set by the page: returns the signature pad's stroke data (JSON), or null when it is empty.</summary>
    public Func<string?>? ReadSignature { get; set; }

    public ObservableCollection<SOPModel> PickerSops { get; } = [];

    [ObservableProperty]
    private SOPModel? _sop;

    [ObservableProperty]
    private SOPModel? _selectedPickerSop;

    [ObservableProperty]
    private DateTime? _effectiveDate;

    [ObservableProperty]
    private bool _isDatePickerOpen;

    [ObservableProperty]
    private bool _hasSignature;

    [ObservableProperty]
    private string? _fieldError;

    [ObservableProperty]
    private bool _isConfirmOpen;

    [ObservableProperty]
    private bool _isBannerVisible;

    [ObservableProperty]
    private string _bannerText = string.Empty;

    /// <summary>Raised after a successful publish so the page can clear the signature pad.</summary>
    public event EventHandler? Published;

    public bool HasSop => Sop is { Status: SOPStatus.Approved or SOPStatus.Published };
    public bool HasNoSop => !HasSop;
    public string SopId => Sop?.Id ?? string.Empty;
    public string Title => Sop?.Title ?? string.Empty;
    public string Department => Sop?.Department ?? string.Empty;
    public string VersionLabel => Sop?.VersionLabel ?? string.Empty;
    public SOPStatus Status => Sop?.Status ?? SOPStatus.Approved;
    public string ContentHtml => Sop?.ContentHtml ?? string.Empty;
    public string ApproverName => Sop?.ApprovedBy ?? SOPService.CurrentUser;
    public string ApprovalStatusLabel => Sop?.Status.ToDisplay() ?? string.Empty;
    public string EffectiveLabel => (Sop?.Publication?.EffectiveDate ?? EffectiveDate) is { } d ? d.ToString("yyyy-MM-dd") : "Select a date";
    public bool CanPublish => Sop is { Status: SOPStatus.Approved };
    public string? NotApprovedReason => HasSop && !CanPublish ? NotApprovedMessage : null;
    public bool IsEditable => CanPublish;

    public string ApprovalSummary => Sop is { } s
        ? $"Reviewed by {s.Reviewer ?? "—"} · Approved by {s.ApprovedBy ?? "—"}" + (s.ApprovedOn is { } on ? $" on {on.ToLocalTime():yyyy-MM-dd}" : string.Empty)
        : string.Empty;

    protected override Task RefreshAsync()
    {
        PickerSops.Clear();
        foreach (var s in Sops.Sops.Where(s => s.Status == SOPStatus.Approved))
        {
            PickerSops.Add(s);
        }

        var next = Sops.CurrentSop;
        if (next?.Id != Sop?.Id)
        {
            EffectiveDate = null;
            FieldError = null;
            HasSignature = false;
        }
        if (_bannerSopId != next?.Id)
        {
            IsBannerVisible = false;
        }
        Sop = next;
        return Task.CompletedTask;
    }

    partial void OnSopChanged(SOPModel? value)
    {
        foreach (var name in new[]
        {
            nameof(HasSop), nameof(HasNoSop), nameof(SopId), nameof(Title), nameof(Department), nameof(VersionLabel), nameof(Status),
            nameof(ContentHtml), nameof(ApproverName), nameof(ApprovalStatusLabel), nameof(EffectiveLabel), nameof(CanPublish),
            nameof(NotApprovedReason), nameof(IsEditable), nameof(ApprovalSummary)
        })
        {
            OnPropertyChanged(name);
        }
    }

    partial void OnEffectiveDateChanged(DateTime? value)
    {
        OnPropertyChanged(nameof(EffectiveLabel));
        if (value is not null && FieldError == NoDateMessage)
        {
            FieldError = null;
        }
    }

    partial void OnHasSignatureChanged(bool value)
    {
        if (value && FieldError == NoSignatureMessage)
        {
            FieldError = null;
        }
    }

    partial void OnSelectedPickerSopChanged(SOPModel? value)
    {
        if (value is not null)
        {
            Sops.CurrentSop = value;
        }
    }

    [RelayCommand]
    private void OpenDatePicker()
    {
        if (CanPublish)
        {
            IsDatePickerOpen = true;
        }
    }

    /// <summary>Checks the publication rules and, when they pass, asks for confirmation.</summary>
    [RelayCommand]
    private void RequestPublish()
    {
        ErrorMessage = null;
        if (!CanPublish)
        {
            FieldError = NotApprovedMessage;
            return;
        }
        if (!HasSignature)
        {
            FieldError = NoSignatureMessage;
            return;
        }
        if (EffectiveDate is null)
        {
            FieldError = NoDateMessage;
            return;
        }
        FieldError = null;
        IsConfirmOpen = true;
    }

    [RelayCommand]
    private void CancelConfirm() => IsConfirmOpen = false;

    [RelayCommand]
    private Task ConfirmPublish() => RunAsync(async () =>
    {
        IsConfirmOpen = false;
        if (Sop is null)
        {
            return;
        }
        var strokes = ReadSignature?.Invoke();
        if (string.IsNullOrWhiteSpace(strokes))
        {
            FieldError = NoSignatureMessage;
            return;
        }
        var result = await Sops.PublishAsync(Sop.Id, strokes, EffectiveDate);
        if (!result.Success)
        {
            ErrorMessage = result.Message;
            return;
        }
        var published = result.Sop!;
        _bannerSopId = published.Id;
        BannerText = $"Publication confirmed: {published.Id} (v{published.Version}) signed by {published.Publication!.Approver}, " +
                     $"effective {published.Publication.EffectiveDate:yyyy-MM-dd}.";
        IsBannerVisible = true;
        HasSignature = false;
        Published?.Invoke(this, EventArgs.Empty);
    });

    [RelayCommand]
    private Task ViewTimeline() => Navigation.GoToAsync(Routes.Timeline);
}
