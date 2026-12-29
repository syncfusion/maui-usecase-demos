using SOPQualityManagement.ViewModels;

namespace SOPQualityManagement.Views;

public partial class AuditTimelinePage : BasePage
{
    public AuditTimelinePage(AuditTimelineViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
