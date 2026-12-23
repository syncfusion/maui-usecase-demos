using Microsoft.Extensions.Logging;
using SOPQualityManagement.Services;

namespace SOPQualityManagement.ViewModels;

public sealed partial class SOPEditorViewModel(SOPService sops, NavigationService navigation, LayoutState layout, ILogger<SOPEditorViewModel> logger)
    : PageViewModel(sops, navigation, layout, logger)
{
    protected override Task RefreshAsync() => Task.CompletedTask;
}
