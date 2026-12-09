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
            ArrangeFields(_planner.IsRecurring);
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

    private void Detach()
    {
        if (_planner is not null)
        {
            _planner.PropertyChanged -= OnPlannerPropertyChanged;
            _planner = null;
        }
    }

    // Presentation only. SfDataForm measures a custom editor once, so an error line that appears later would be
    // clipped. The row grows by that line while the error shows and returns to its content height when it clears.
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
                break;
            case nameof(DepositPlannerViewModel.AccountError):
                FitRow(AccountItem, _planner.AccountError);
                break;
            case nameof(DepositPlannerViewModel.NameError):
                FitRow(NameItem, _planner.NameError);
                break;
            case nameof(DepositPlannerViewModel.AmountError):
                FitRow(AmountItem, _planner.AmountError);
                break;
            case nameof(DepositPlannerViewModel.DateError):
                FitRow(DateItem, _planner.DateError);
                break;
        }
    }

    private void FitRow(DataFormCustomItem item, string? error)
    {
        // Dispatched so the error line is visible before the row is measured.
        Dispatcher.Dispatch(() =>
        {
            if (string.IsNullOrEmpty(error))
            {
                item.EditorHeight = double.NaN;
                return;
            }

            if (item.EditorView is View { Width: > 0 } view)
            {
                item.EditorHeight = view.Measure(view.Width, double.PositiveInfinity).Height;
            }
        });
    }
}
