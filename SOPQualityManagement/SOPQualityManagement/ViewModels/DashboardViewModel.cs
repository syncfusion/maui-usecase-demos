using Microsoft.Extensions.Logging;
using SOPQualityManagement.Services;

namespace SOPQualityManagement.ViewModels;

public sealed partial class DashboardViewModel(SOPService sops, NavigationService navigation, LayoutState layout, ILogger<DashboardViewModel> logger)
    : PageViewModel(sops, navigation, layout, logger)
{
    protected override Task RefreshAsync() => Task.CompletedTask;
}
