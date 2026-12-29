using System.ComponentModel;
using SOPQualityManagement.ViewModels;

namespace SOPQualityManagement.Views;

public partial class PublishPage : BasePage
{
    private readonly PublishViewModel _viewModel;

    public PublishPage(PublishViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        viewModel.ReadSignature = () => Signature.IsEmpty ? null : Signature.ExportStrokeData();
        viewModel.Published += (_, _) => Signature.Clear();
        viewModel.PropertyChanged += OnViewModelPropertyChanged;
        Signature.DrawCompleted += (_, _) => _viewModel.HasSignature = !Signature.IsEmpty;
        EffectiveDatePicker.SelectedDate = DateTime.Today;
        ApplyLayout();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(PageViewModel.IsCompact):
                ApplyLayout();
                break;
            case nameof(PublishViewModel.SopId):
                // A different SOP starts with an empty signature pad.
                Signature.Clear();
                break;
        }
    }

    private void OnClearClicked(object? sender, EventArgs e)
    {
        Signature.Clear();
        _viewModel.HasSignature = false;
    }

    private void OnDateOkClicked(object? sender, EventArgs e) => _viewModel.EffectiveDate = EffectiveDatePicker.SelectedDate?.Date;

    /// <summary>Desktop: preview and publication side by side. Compact: stacked, Publish at the bottom.</summary>
    private void ApplyLayout()
    {
        var compact = _viewModel.IsCompact;
        Body.Padding = compact ? new Thickness(12) : new Thickness(24, 16);
        Workspace.ColumnDefinitions.Clear();
        Workspace.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        if (compact)
        {
            Grid.SetColumn(PublishCard, 0);
            Grid.SetRow(PublishCard, 1);
        }
        else
        {
            Workspace.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(380)));
            Grid.SetColumn(PublishCard, 1);
            Grid.SetRow(PublishCard, 0);
        }
    }
}
