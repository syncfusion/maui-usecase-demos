using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using SOPQualityManagement.Models;
using SOPQualityManagement.Services;

namespace SOPQualityManagement.ViewModels;

/// <summary>SOP Editor: edits the current SOP's HTML in the Rich Text Editor; Draft and Changes Requested only.</summary>
public sealed partial class SOPEditorViewModel : PageViewModel
{
    public const string EmptyContentMessage = "Add SOP content before submitting for review.";

    private readonly DocumentConversionService _conversion;
    private string? _loadedKey;

    public SOPEditorViewModel(SOPService sops, NavigationService navigation, LayoutState layout,
        DocumentConversionService conversion, ILogger<SOPEditorViewModel> logger)
        : base(sops, navigation, layout, logger)
    {
        _conversion = conversion;
        Sops.Changed += (_, _) => MainThread.BeginInvokeOnMainThread(() => _ = RunAsync(RefreshAsync));
    }

    /// <summary>Set by the page: returns the HTML currently in the editor.</summary>
    public Func<string>? ReadContent { get; set; }

    public ObservableCollection<SOPModel> PickerSops { get; } = [];
    public ObservableCollection<ReviewCommentModel> ChangeRequests { get; } = [];

    [ObservableProperty]
    private SOPModel? _sop;

    [ObservableProperty]
    private SOPModel? _selectedPickerSop;

    /// <summary>The HTML to show in the editor. ContentRevision changes every time the editor must be reloaded.</summary>
    [ObservableProperty]
    private string _html = string.Empty;

    [ObservableProperty]
    private int _contentRevision;

    [ObservableProperty]
    private bool _isBusy;

    public bool HasSop => Sop is not null;
    public bool HasNoSop => Sop is null;
    public string Title => Sop?.Title ?? string.Empty;
    public string SopId => Sop?.Id ?? string.Empty;
    public string SopType => Sop?.SopType ?? string.Empty;
    public string Department => Sop?.Department ?? string.Empty;
    public string Owner => Sop?.Owner ?? string.Empty;
    public string VersionLabel => Sop?.VersionLabel ?? string.Empty;
    public SOPStatus Status => Sop?.Status ?? SOPStatus.Draft;
    public bool CanEdit => Sop is { } s && Sops.CanPerform(s, WorkflowAction.Edit);
    public bool IsReadOnly => !CanEdit;
    public bool IsPublished => Sop?.Status == SOPStatus.Published;
    public bool HasChangeRequests => ChangeRequests.Count > 0;
    public string SubmitText => Sop?.Status == SOPStatus.ChangesRequested ? "Resubmit for Review" : "Submit for Review";
    public string TargetLabel => Sop?.Publication is { } p ? p.EffectiveDate.ToString("yyyy-MM-dd") : "Not set";

    public string ReadOnlyReason => Sop?.Status switch
    {
        SOPStatus.InReview => "This SOP is in review and read-only.",
        SOPStatus.Approved => "This SOP is approved and read-only until it is published.",
        SOPStatus.Published => "This SOP is published and read-only. Create a revision to change it.",
        _ => string.Empty
    };

    protected override Task RefreshAsync()
    {
        PickerSops.Clear();
        foreach (var s in Sops.Sops.Where(s => s.Status is SOPStatus.Draft or SOPStatus.ChangesRequested))
        {
            PickerSops.Add(s);
        }

        Sop = Sops.CurrentSop;
        ChangeRequests.Clear();
        if (Sop is { Status: SOPStatus.ChangesRequested } current)
        {
            foreach (var c in Sops.GetChangeRequests(current))
            {
                ChangeRequests.Add(c);
            }
        }

        // Reload the editor only for another SOP, version or status, so unsaved text survives a failed save.
        var key = Sop is null ? null : $"{Sop.Id}|{Sop.Version}|{Sop.Status}";
        if (key != _loadedKey)
        {
            _loadedKey = key;
            Html = Sop?.ContentHtml ?? string.Empty;
            ContentRevision++;
        }
        return Task.CompletedTask;
    }

    partial void OnSopChanged(SOPModel? value)
    {
        foreach (var name in new[]
        {
            nameof(HasSop), nameof(HasNoSop), nameof(Title), nameof(SopId), nameof(SopType), nameof(Department), nameof(Owner),
            nameof(VersionLabel), nameof(Status), nameof(CanEdit), nameof(IsReadOnly), nameof(IsPublished), nameof(SubmitText),
            nameof(TargetLabel), nameof(ReadOnlyReason)
        })
        {
            OnPropertyChanged(name);
        }
    }

    partial void OnSelectedPickerSopChanged(SOPModel? value)
    {
        if (value is not null)
        {
            Sops.CurrentSop = value;
        }
    }

    private string CurrentContent() => ReadContent?.Invoke() ?? Sop?.ContentHtml ?? string.Empty;

    [RelayCommand]
    private Task SaveDraft() => RunAsync(async () =>
    {
        if (Sop is null)
        {
            return;
        }
        var result = await Sops.SaveDraftAsync(Sop.Id, CurrentContent());
        Show(result.Success ? WorkflowResult.Ok("Draft saved") : result);
    });

    [RelayCommand]
    private Task Submit() => RunAsync(async () =>
    {
        if (Sop is null)
        {
            return;
        }
        var html = CurrentContent();
        if (!SOPService.ValidateContent(html))
        {
            ErrorMessage = EmptyContentMessage;
            InfoMessage = null;
            return;
        }
        var result = await Sops.SubmitAsync(Sop.Id, html);
        Show(result);
        if (result.Success)
        {
            await Navigation.GoToAsync(Routes.Review);
        }
    });

    [RelayCommand]
    private Task CreateRevision() => RunAsync(async () =>
    {
        if (Sop is null)
        {
            return;
        }
        Show(await Sops.CreateRevisionAsync(Sop.Id));
    });

    [RelayCommand]
    private Task Export() => RunAsync(async () =>
    {
        if (Sop is not { Status: SOPStatus.Published } sop)
        {
            return;
        }
        IsBusy = true;
        try
        {
            var bytes = await Task.Run(() => _conversion.HtmlToPdf(sop.Id, sop.Title, sop.Version, sop.Publication?.EffectiveDate, sop.ContentHtml));
            var path = Path.Combine(FileSystem.CacheDirectory, $"{sop.Id}-v{sop.Version}.pdf");
            await File.WriteAllBytesAsync(path, bytes);
            await Share.Default.RequestAsync(new ShareFileRequest { Title = $"Export {sop.Id}", File = new ShareFile(path) });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Logger.LogError(ex, "PDF export failed.");
            ErrorMessage = "Could not export the PDF. Try again.";
        }
        finally
        {
            IsBusy = false;
        }
    });

    [RelayCommand]
    private Task CreateNew() => Navigation.GoToAsync(Routes.Upload);
}
