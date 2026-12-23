using SOPQualityManagement.ViewModels;

namespace SOPQualityManagement.Views;

public partial class UploadSOPPage : BasePage
{
    public UploadSOPPage(UploadSOPViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
