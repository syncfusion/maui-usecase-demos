using System.ComponentModel;
using DepositConnect.ViewModels;
using Syncfusion.Maui.DataForm;

namespace DepositConnect.Views.Controls;

public partial class PlannerForm : ContentView
{
    private DepositPlannerViewModel? _planner;

    public PlannerForm()
    {
        InitializeComponent();
        // The planner is a singleton, so the handlers must not outlive this form: attach while loaded, detach on unload.
        Loaded += (_, _) => Attach();
        Unloaded += (_, _) => Detach();
    }

    private DataFormCustomItem[] RowItems => [ProductItem, AccountItem, NameItem, AmountItem, DateItem];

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
            ArrangeFields(_planner.IsRecurring);
        }

        foreach (var item in RowItems)
        {
            item.EditorView.SizeChanged += OnRowSizeChanged;
        }

        FitRows();
    }

    private void Detach()
    {
        if (_planner is not null)
        {
            _planner.PropertyChanged -= OnPlannerPropertyChanged;
            _planner = null;
        }

        foreach (var item in RowItems)
        {
            item.EditorView.SizeChanged -= OnRowSizeChanged;
        }
    }

    // Presentation only: Recurring shows three equal columns (frequency, tenure, start date), Fixed two.
    private void ArrangeFields(bool isRecurring)
    {
        FieldGrid.ColumnDefinitions = isRecurring
            ? new ColumnDefinitionCollection { new(GridLength.Star), new(GridLength.Star), new(GridLength.Star) }
            : new ColumnDefinitionCollection { new(GridLength.Star), new(GridLength.Star) };
        FrequencyField.IsVisible = isRecurring;
        Grid.SetColumn(FrequencyField, 0);
        Grid.SetColumn(TenureField, isRecurring ? 1 : 0);
        Grid.SetColumn(DateField, isRecurring ? 2 : 1);
    }

    private void OnPlannerPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_planner is null)
        {
            return;
        }

        switch (e.PropertyName)
        {
            case nameof(DepositPlannerViewModel.IsRecurring):
                ArrangeFields(_planner.IsRecurring);
                FitRows();
                break;
            case nameof(DepositPlannerViewModel.AccountError):
            case nameof(DepositPlannerViewModel.NameError):
            case nameof(DepositPlannerViewModel.AmountError):
            case nameof(DepositPlannerViewModel.DateError):
                FitRows();
                break;
        }
    }

    private void OnRowSizeChanged(object? sender, EventArgs e) => FitRows();

    // SfDataForm measures a custom editor once, and that first measure can be too short, which clipped the
    // tenure and start date row until something else re-laid the form out. So every row is re-measured at its
    // real width whenever its size or its error line changes. Dispatched so the layout pass has finished.
    private void FitRows() =>
        Dispatcher.Dispatch(() =>
        {
            foreach (var item in RowItems)
            {
                if (item.EditorView is { Width: > 0 } view)
                {
                    var height = view.Measure(view.Width, double.PositiveInfinity).Height;
                    if (!(Math.Abs(item.EditorHeight - height) < 0.5))
                    {
                        item.EditorHeight = height;
                    }
                }
            }
        });
}
