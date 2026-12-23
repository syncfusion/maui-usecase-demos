using SOPQualityManagement.ViewModels;

namespace SOPQualityManagement.Views;

public partial class ReviewPage : BasePage
{
    public ReviewPage(ReviewViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
