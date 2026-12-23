using System.ComponentModel;
using SOPQualityManagement.ViewModels;
using Syncfusion.Maui.DataGrid;

namespace SOPQualityManagement.Views;

public partial class DashboardPage : BasePage
{
    private readonly DashboardViewModel _viewModel;

    public DashboardPage(DashboardViewModel viewModel)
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

    /// <summary>Desktop: four cards in a row and all columns. Compact: two card columns, a shorter grid opened by row tap.</summary>
    private void ApplyLayout()
    {
        var compact = _viewModel.IsCompact;
        var columns = compact ? 2 : 4;
        CardsGrid.ColumnDefinitions.Clear();
        CardsGrid.RowDefinitions.Clear();
        for (var i = 0; i < columns; i++)
        {
            CardsGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        }
        for (var i = 0; i < 4 / columns; i++)
        {
            CardsGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        }
        for (var i = 0; i < CardsGrid.Children.Count; i++)
        {
            var card = (View)CardsGrid.Children[i];
            Grid.SetColumn(card, i % columns);
            Grid.SetRow(card, i / columns);
        }

        Body.Padding = compact ? new Thickness(12, 12) : new Thickness(24, 20);
        Body.RowSpacing = compact ? 12 : 16;
        ArrangeFilters(compact);
        ApplyColumns();
    }

    private void ArrangeFilters(bool compact)
    {
        FilterBar.ColumnDefinitions.Clear();
        FilterBar.RowDefinitions.Clear();
        if (compact)
        {
            FilterBar.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            FilterBar.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            FilterBar.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            FilterBar.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Place(SearchBox, 0, 0, 2);
            Place(DepartmentFilter, 1, 0, 1);
            Place(StatusFilter, 1, 1, 1);
        }
        else
        {
            FilterBar.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            FilterBar.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            FilterBar.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            Place(SearchBox, 0, 0, 1);
            Place(DepartmentFilter, 0, 1, 1);
            Place(StatusFilter, 0, 2, 1);
        }
        DepartmentCombo.WidthRequest = StatusCombo.WidthRequest = compact ? -1 : 200;

        static void Place(View view, int row, int column, int span)
        {
            Grid.SetRow(view, row);
            Grid.SetColumn(view, column);
            Grid.SetColumnSpan(view, span);
        }
    }

    // Owner and Last Updated need a wide window; the Actions column is desktop only (compact rows open on tap).
    private const double AllColumnsWidth = 1150;

    private void ApplyColumns()
    {
        var compact = _viewModel.IsCompact;
        var wide = !compact && (SopGrid.Width <= 0 || SopGrid.Width >= AllColumnsWidth);

        // Compact: a simplified list with one card-style column; a row opens on tap.
        foreach (var column in SopGrid.Columns)
        {
            column.Visible = column == CompactColumn ? compact : !compact;
        }
        OwnerColumn.Visible = wide;
        UpdatedColumn.Visible = wide;
        SopGrid.HeaderRowHeight = compact ? 0 : 48;
        SopGrid.RowHeight = compact ? 84 : 52;

        if (SopGrid.Width > 0)
        {
            // Leave room for the vertical scroll bar.
            var available = SopGrid.Width - 8;
            CompactColumn.Width = available;
            var others = SopGrid.Columns.Where(c => c != TitleColumn && c != CompactColumn && c.Visible).Sum(c => c.Width);
            TitleColumn.Width = Math.Max(200, available - others);
        }
    }

    private void OnGridSizeChanged(object? sender, EventArgs e) => ApplyColumns();

    private void OnCellTapped(object? sender, DataGridCellTappedEventArgs e) => _viewModel.CellTappedCommand.Execute(e);

    private static SopRow? RowOf(object? sender) => (sender as BindableObject)?.BindingContext as SopRow;

    private void OnOpenClicked(object? sender, EventArgs e) => _viewModel.OpenCommand.Execute(RowOf(sender));
    private void OnEditClicked(object? sender, EventArgs e) => _viewModel.EditCommand.Execute(RowOf(sender));
    private void OnReviewClicked(object? sender, EventArgs e) => _viewModel.ReviewCommand.Execute(RowOf(sender));
    private void OnSignClicked(object? sender, EventArgs e) => _viewModel.SignCommand.Execute(RowOf(sender));
    private void OnAuditClicked(object? sender, EventArgs e) => _viewModel.AuditCommand.Execute(RowOf(sender));
}
