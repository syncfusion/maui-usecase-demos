using Microsoft.Extensions.Logging;
using SOPQualityManagement.Services;

namespace SOPQualityManagement.ViewModels;

public sealed partial class UploadSOPViewModel(SOPService sops, NavigationService navigation, LayoutState layout, ILogger<UploadSOPViewModel> logger)
    : PageViewModel(sops, navigation, layout, logger)
{
    /// <summary>Clears the file, template and metadata for a new SOP.</summary>
    public void Reset()
    {
    }

    protected override Task RefreshAsync() => Task.CompletedTask;
}
