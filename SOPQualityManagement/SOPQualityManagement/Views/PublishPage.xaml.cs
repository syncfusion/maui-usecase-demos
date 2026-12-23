using SOPQualityManagement.ViewModels;

namespace SOPQualityManagement.Views;

public partial class PublishPage : BasePage
{
    public PublishPage(PublishViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
