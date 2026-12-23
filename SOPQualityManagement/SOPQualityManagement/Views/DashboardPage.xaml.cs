using SOPQualityManagement.ViewModels;

namespace SOPQualityManagement.Views;

public partial class DashboardPage : BasePage
{
    public DashboardPage(DashboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
