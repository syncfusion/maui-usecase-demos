using Microsoft.Extensions.Logging;
using SOPQualityManagement.Services;

namespace SOPQualityManagement.ViewModels;

public sealed partial class ReviewViewModel(SOPService sops, NavigationService navigation, LayoutState layout, ILogger<ReviewViewModel> logger)
    : PageViewModel(sops, navigation, layout, logger)
{
    protected override Task RefreshAsync() => Task.CompletedTask;
}
