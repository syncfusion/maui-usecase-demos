using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using SOPQualityManagement.Models;
using SOPQualityManagement.Services;

namespace SOPQualityManagement.ViewModels;

/// <summary>
/// Upload SOP: pick a DOCX or a template (one source at a time), fill the metadata and create the Draft.
/// The ViewModel is a singleton, so the input is kept while the user visits other screens before continuing.
/// </summary>
public sealed partial class UploadSOPViewModel : PageViewModel
{
    public const string NoSourceMessage = "Upload a DOCX file or select a template.";

    private static readonly FilePickerFileType DocxFileType = new(new Dictionary<DevicePlatform, IEnumerable<string>>
    {
        [DevicePlatform.Android] = ["application/vnd.openxmlformats-officedocument.wordprocessingml.document"],
        [DevicePlatform.iOS] = ["org.openxmlformats.wordprocessingml.document"],
        [DevicePlatform.MacCatalyst] = ["org.openxmlformats.wordprocessingml.document"],
        [DevicePlatform.WinUI] = [".docx"]
    });

    private readonly DocumentConversionService _conversion;
    private readonly IFilePicker _filePicker;
    private byte[]? _originalFile;
    private string? _uploadedHtml;

    public UploadSOPViewModel(SOPService sops, NavigationService navigation, LayoutState layout,
        DocumentConversionService conversion, IFilePicker filePicker, ILogger<UploadSOPViewModel> logger)
        : base(sops, navigation, layout, logger)
    {
        _conversion = conversion;
        _filePicker = filePicker;
    }

    public SOPMetadata Metadata { get; } = new();

    public ObservableCollection<SOPTemplateModel> Templates { get; } = [];

    public IReadOnlyList<string> Departments => Sops.Departments;
    public IReadOnlyList<string> SopTypes => Sops.SopTypes;
    public IReadOnlyList<string> Owners => Sops.Users.Select(u => u.Name).ToList();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasFile))]
    private string? _fileName;

    [ObservableProperty]
    private string? _fileSizeLabel;

    [ObservableProperty]
    private string? _fileError;

    [ObservableProperty]
    private string? _sourceError;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(BrowseCommand), nameof(ContinueCommand))]
    private bool _isBusy;

    public bool HasFile => FileName is not null;

    private SOPTemplateModel? SelectedTemplate => Templates.FirstOrDefault(t => t.IsSelected);

    protected override Task RefreshAsync()
    {
        if (Templates.Count == 0)
        {
            foreach (var template in Sops.Templates)
            {
                Templates.Add(template);
            }
        }
        return Task.CompletedTask;
    }

    /// <summary>Clears the file, template and metadata for a new SOP.</summary>
    public void Reset()
    {
        ClearFile();
        FileError = null;
        SourceError = null;
        ErrorMessage = null;
        foreach (var template in Templates)
        {
            template.IsSelected = false;
        }
        Metadata.Clear();
    }

    private bool CanUseForm() => !IsBusy;

    [RelayCommand(CanExecute = nameof(CanUseForm))]
    private async Task Browse()
    {
        FileResult? picked;
        try
        {
            picked = await _filePicker.PickAsync(new PickOptions { PickerTitle = "Select a Word (.docx) document", FileTypes = DocxFileType });
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "File picker failed.");
            FileError = "The file picker could not be opened.";
            return;
        }
        if (picked is null)
        {
            return;
        }

        IsBusy = true;
        try
        {
            await LoadFileAsync(picked);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadFileAsync(FileResult picked)
    {
        FileError = null;
        SourceError = null;

        // Check the type first, then read at most one byte over the limit, so a huge file is never fully loaded.
        if (DocumentConversionService.ValidateFile(picked.FileName, 0) is { } typeError)
        {
            RejectFile(picked.FileName, typeError);
            return;
        }

        byte[] bytes;
        try
        {
            await using var source = await picked.OpenReadAsync();
            using var buffer = new MemoryStream();
            var chunk = new byte[81920];
            int read;
            while ((read = await source.ReadAsync(chunk)) > 0)
            {
                buffer.Write(chunk, 0, read);
                if (buffer.Length > DocumentConversionService.MaxUploadBytes)
                {
                    break;
                }
            }
            bytes = buffer.ToArray();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Logger.LogError(ex, "Could not read {File}.", picked.FileName);
            RejectFile(picked.FileName, "The file could not be read.");
            return;
        }

        if (DocumentConversionService.ValidateFile(picked.FileName, bytes.LongLength) is { } sizeError)
        {
            RejectFile(picked.FileName, sizeError);
            return;
        }

        try
        {
            var content = await Task.Run(() =>
            {
                using var stream = new MemoryStream(bytes, writable: false);
                return _conversion.ConvertDocxToHtml(stream);
            });
            _uploadedHtml = content.Html;
            _originalFile = bytes;
            FileName = picked.FileName;
            FileSizeLabel = FormatSize(bytes.LongLength);
            foreach (var template in Templates)
            {
                template.IsSelected = false;
            }
            if (string.IsNullOrWhiteSpace(Metadata.Title) && content.Title is { } title)
            {
                Metadata.Title = title;
            }
        }
        catch (InvalidDocumentException ex)
        {
            RejectFile(picked.FileName, ex.Message);
        }
    }

    private void RejectFile(string fileName, string message)
    {
        ClearFile();
        FileError = $"{fileName}: {message}";
    }

    private void ClearFile()
    {
        FileName = null;
        FileSizeLabel = null;
        _uploadedHtml = null;
        _originalFile = null;
    }

    [RelayCommand]
    private void SelectTemplate(SOPTemplateModel? template)
    {
        if (template is null)
        {
            return;
        }
        foreach (var t in Templates)
        {
            t.IsSelected = t == template;
        }
        ClearFile();
        FileError = null;
        SourceError = null;
        Metadata.SopType = template.SopType;
    }

    [RelayCommand]
    private Task Cancel()
    {
        Reset();
        return Navigation.GoToAsync(Routes.Dashboard);
    }

    /// <summary>Creates the Draft and opens the Editor. The view validates the form first so the field messages show.</summary>
    [RelayCommand(CanExecute = nameof(CanUseForm))]
    private Task Continue() => RunAsync(async () =>
    {
        ErrorMessage = null;
        var template = SelectedTemplate;
        SourceError = _uploadedHtml is null && template is null ? NoSourceMessage : null;
        if (!Metadata.IsValid || SourceError is not null)
        {
            return;
        }

        var fromFile = _uploadedHtml is not null;
        var request = new NewSopRequest(
            Metadata.Title!, Metadata.Department!, Metadata.Owner!, Metadata.SopType!,
            fromFile ? _uploadedHtml! : template!.ContentHtml,
            fromFile ? FileName : null,
            fromFile ? null : template!.Id,
            fromFile ? $"Uploaded {FileName} ({FileSizeLabel}) and converted it for editing."
                     : $"Created from the {template!.Name} template ({template.Id}).",
            fromFile ? _originalFile : null);

        IsBusy = true;
        try
        {
            var result = await Sops.CreateAsync(request);
            if (!result.Success)
            {
                Show(result);
                return;
            }
            Sops.CurrentSop = result.Sop;
            Reset();
            await Navigation.GoToAsync(Routes.Editor);
        }
        finally
        {
            IsBusy = false;
        }
    });

    private static string FormatSize(long bytes) =>
        bytes >= 1024 * 1024 ? $"{bytes / (1024d * 1024):0.0} MB" : $"{Math.Max(1, bytes / 1024)} KB";
}
