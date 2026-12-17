using System.ComponentModel;
using DepositConnect.ViewModels;

namespace DepositConnect.Views.Controls;

public partial class PlannerForm : ContentView
{
    // Below this form width the tenure, frequency and start date fields stack one per row, so no field wraps.
    private const double StackedWidth = 440;

    private DepositPlannerViewModel? _planner;

    // The desktop date picker popup is anchored to this field.
    public View StartDateAnchor => DateField;

    public PlannerForm()
    {
        InitializeComponent();
        SizeChanged += (_, _) => Arrange();
        // The planner is a singleton, so the handler must not outlive this form: attach while loaded, detach on unload.
        Loaded += (_, _) => Attach();
        Unloaded += (_, _) => Detach();
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
        if (IsLoaded)
        {
            Attach();
        }
    }

    private void Attach()
    {
        Detach();
        _planner = BindingContext as DepositPlannerViewModel;
        if (_planner is not null)
        {
            _planner.PropertyChanged += OnPlannerPropertyChanged;
        }

        Arrange();
    }

    private void Detach()
    {
        if (_planner is not null)
        {
            _planner.PropertyChanged -= OnPlannerPropertyChanged;
            _planner = null;
        }
    }

    private void OnPlannerPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DepositPlannerViewModel.IsRecurring))
        {
            Arrange();
        }
    }

    // Presentation only. Fixed shows tenure and start date; Recurring adds contribution frequency first.
    // Wide: one row with one column per field. Narrow: one field per row, full width.
    private void Arrange()
    {
        var isRecurring = _planner?.IsRecurring ?? false;
        FrequencyField.IsVisible = isRecurring;

        var fields = isRecurring
            ? new[] { FrequencyField, TenureField, DateField }
            : new[] { TenureField, DateField };
        var stacked = Width > 0 && Width < StackedWidth;

        FieldGrid.ColumnDefinitions.Clear();
        FieldGrid.RowDefinitions.Clear();
        for (var i = 0; i < fields.Length; i++)
        {
            if (stacked)
            {
                FieldGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
                Grid.SetRow(fields[i], i);
                Grid.SetColumn(fields[i], 0);
            }
            else
            {
                FieldGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
                Grid.SetRow(fields[i], 0);
                Grid.SetColumn(fields[i], i);
            }
        }
    }
}
