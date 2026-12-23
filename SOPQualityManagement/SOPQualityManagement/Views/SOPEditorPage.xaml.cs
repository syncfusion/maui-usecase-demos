using SOPQualityManagement.ViewModels;

namespace SOPQualityManagement.Views;

public partial class SOPEditorPage : BasePage
{
    public SOPEditorPage(SOPEditorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
