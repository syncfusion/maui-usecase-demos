using System.ComponentModel;
using SOPQualityManagement.ViewModels;

namespace SOPQualityManagement.Views;

public partial class ReviewPage : BasePage
{
    private readonly ReviewViewModel _viewModel;

    public ReviewPage(ReviewViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        viewModel.PropertyChanged += OnViewModelPropertyChanged;
        ApplyLayout();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PageViewModel.IsCompact))
        {
            ApplyLayout();
        }
    }

    /// <summary>Desktop: baseline, current and review panel in a row. Compact: revision tabs with the review panel below.</summary>
    private void ApplyLayout()
    {
        var compact = _viewModel.IsCompact;
        Body.Padding = compact ? new Thickness(12) : new Thickness(24, 16);
        Workspace.ColumnDefinitions.Clear();
        if (compact)
        {
            Workspace.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            Grid.SetColumn(ReviewPanel, 0);
            Grid.SetRow(ReviewPanel, 1);
        }
        else
        {
            Workspace.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            Workspace.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            Workspace.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(320)));
            Grid.SetColumn(ReviewPanel, 2);
            Grid.SetRow(ReviewPanel, 0);
        }
        Grid.SetColumnSpan(RevisionTabs, compact ? 1 : 3);
    }
}
