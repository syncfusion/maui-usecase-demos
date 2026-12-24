using Syncfusion.Maui.Calendar;
using Syncfusion.Maui.Popup;
using Syncfusion.Maui.Toolkit.Buttons;

namespace SprintManagementBoard;

/// <summary>
/// Single page for all platforms. Layout differences are expressed in XAML with OnIdiom.
/// </summary>
public partial class MainPage : ContentPage
{
	private readonly TasksViewModel _viewModel;
	private readonly ITaskService _taskService;
	private string _selectedView = "kanban";
	private SfButton? _selectedGanttButton;
	private SfButton? _hoveredGanttButton;
	private bool _expandOnGanttRefresh;

	public MainPage()
	{
		InitializeComponent();
		_taskService = SprintManagementBoard.App.Services?.GetService(typeof(ITaskService)) as ITaskService ?? new MockTaskService();
		_viewModel = SprintManagementBoard.App.Services?.GetService(typeof(TasksViewModel)) as TasksViewModel ?? new TasksViewModel(_taskService);
		BindingContext = _viewModel;
        UpdateDateRangeLabel();
		_viewModel.PropertyChanged += (_, e) =>
		{
			if (e.PropertyName is nameof(TasksViewModel.StartDateFilter) or nameof(TasksViewModel.EndDateFilter))
				UpdateDateRangeLabel();
		};
        SizeChanged += (_, _) =>
		{
			if (dateRangePopup.IsOpen) ShowDateRangePopup();
		};
		RequestedThemeChanged();
		Application.Current!.RequestedThemeChanged += (_, _) => RequestedThemeChanged();
		WireGanttActions();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		_viewModel.LoadCommand?.Execute(null);
		SetSelectedSidebar(_selectedView);
#if DEBUG && WINDOWS
		var start = "SPRINT_START_VIEW";
		if (start == "scheduler" || start == "datagrid") Dispatcher.DispatchDelayed(TimeSpan.FromSeconds(3), () => ShowView(start));
		else if (start == "popup") Dispatcher.DispatchDelayed(TimeSpan.FromSeconds(3), () => NewTask_Clicked(null, EventArgs.Empty));
#endif
	}

	private static async Task SafeExecuteAsync(Func<Task> action)
	{
		try { await action(); }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

	// ---------- Date range ----------

	private const double PopupMargin = 16;
	private const double PopupGap = 8;
	private const double MaxPopupWidth = 330;
	private const double MaxPopupHeight = 380;

	private DateTime? _taskStartDate;
	private DateTime? _taskEndDate;
	private bool _editingStartDate;

	private void ShowDateRange_Clicked(object? sender, EventArgs e)
	{
		var start = _viewModel.StartDateFilter;
		var end = _viewModel.EndDateFilter;
		_viewModel.PendingDateRange = start is DateTime from ? new CalendarDateRange(from, end ?? from) : null;
		var shown = start ?? DateTime.Today;
		_viewModel.PendingDisplayDate = new DateTime(shown.Year, shown.Month, 1);
		ShowDateRangePopup();
	}

    /// <summary>
    /// Sizes the popup to the space left below the date chip and aligns its right edge with the chip,
    /// shifted sideways so it stays inside the window.
    /// </summary>
    private void ShowDateRangePopup()
    {
        if (Width <= 0 || Height <= 0)
            return;

        var width = Math.Min(MaxPopupWidth, Width - 2 * PopupMargin);

        if (DeviceInfo.Platform == DevicePlatform.Android)
        {
            dateRangePopup.WidthRequest = width;
            dateRangePopup.HeightRequest = Math.Min(MaxPopupHeight, Height - 2 * PopupMargin);
            dateRangePopup.IsOpen = true;
            return;
        }

        var chipOrigin = PointOnPage(DateRangeChip);

        var availableHeight = Height - chipOrigin.Y
                              - DateRangeChip.Height
                              - PopupGap
                              - PopupMargin;

        if (availableHeight <= 0)
            return;

        var height = Math.Min(MaxPopupHeight, availableHeight);

        dateRangePopup.WidthRequest = width;
        dateRangePopup.HeightRequest = height;

        dateRangePopup.ShowRelativeToView(
            DateRangeChip,
            PopupRelativePosition.AlignBottomRight,
            -16,
            PopupGap);
    }

    private void UpdateDateRangeLabel()
    {
        var start = _viewModel.StartDateFilter;
        var end = _viewModel.EndDateFilter;

        if (start.HasValue && end.HasValue)
        {
            DateRangeLabel.Text =
                $"{start.Value:dd MMM yyyy} - {end.Value:dd MMM yyyy}";
        }
        else
        {
            DateRangeLabel.Text = "All dates";
        }
    }

    private static Point PointOnPage(VisualElement element)
	{
		double x = 0, y = 0;
		for (Element? current = element; current is VisualElement visual; current = current.Parent)
		{
			x += visual.X;
			y += visual.Y;
		}
		return new Point(x, y);
	}

	private void OnCalendarSelectionChanged(object? sender, CalendarSelectionChangedEventArgs e)
	{
		if (e.NewValue is CalendarDateRange range)
			_viewModel.PendingDateRange = range;
	}

	private async void ApplyRange_Clicked(object? sender, EventArgs e)
	{
		var range = _viewModel.PendingDateRange;
		if (range?.StartDate is not DateTime start) return;
		var end = range.EndDate ?? start;
		if (end < start) (start, end) = (end, start);
		_viewModel.StartDateFilter = start;
		_viewModel.EndDateFilter = end;
        UpdateDateRangeLabel();
        dateRangePopup.IsOpen = false;
		await SafeExecuteAsync(() => _viewModel.ApplyFilters());
	}

	private void CancelRange_Clicked(object? sender, EventArgs e) => dateRangePopup.IsOpen = false;

	// ---------- Task popup ----------

	private void NewTask_Clicked(object? sender, EventArgs e)
	{
		PopupTitleEntry.Text = string.Empty;
		PopupDescriptionEditor.Text = string.Empty;
		if (PopupUserPicker.ItemsSource != null) PopupUserPicker.SelectedIndex = 0;
		PopupStatusPicker.SelectedIndex = 0;
		SetTaskDate(PopupStartDateText, ref _taskStartDate, DateTime.Today);
		SetTaskDate(PopupEndDateText, ref _taskEndDate, DateTime.Today.AddDays(1));
		PopupProgressEntry.Text = "0";
		taskPopup.IsVisible = true;
	}

	private void PopupStartDateChip_Tapped(object? sender, TappedEventArgs e) => OpenTaskDatePopup(_taskStartDate, isStart: true);

	private void PopupEndDateChip_Tapped(object? sender, TappedEventArgs e) => OpenTaskDatePopup(_taskEndDate, isStart: false);

	private void OpenTaskDatePopup(DateTime? current, bool isStart)
	{
		_editingStartDate = isStart;
		_viewModel.PendingTaskDate = current ?? DateTime.Today;
		taskDatePopup.IsOpen = true;
	}

	private void ApplyTaskDate_Clicked(object? sender, EventArgs e)
	{
		if (_editingStartDate)
			SetTaskDate(PopupStartDateText, ref _taskStartDate, _viewModel.PendingTaskDate);
		else
			SetTaskDate(PopupEndDateText, ref _taskEndDate, _viewModel.PendingTaskDate);
		taskDatePopup.IsOpen = false;
	}

	private void CancelTaskDate_Clicked(object? sender, EventArgs e) => taskDatePopup.IsOpen = false;

	private static void SetTaskDate(Label label, ref DateTime? field, DateTime value)
	{
		field = value;
		label.Text = value.ToString("dd/MM/yyyy");
	}

	private async void SavePopup_Clicked(object? sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(PopupTitleEntry.Text))
		{
			await DisplayAlertAsync("Title required", "Please enter a task title.", "OK");
			return;
		}

		var selectedUser = PopupUserPicker.SelectedItem as UserModel;
		var task = new TaskModel
		{
			Title = PopupTitleEntry.Text.Trim(),
			Name = selectedUser?.Name ?? string.Empty,
			Description = PopupDescriptionEditor.Text,
			AssigneeId = selectedUser?.Id,
			ProjectId = selectedUser?.ProjectId ?? _viewModel.SelectedProject?.Id ?? "Project1",
			Status = PopupStatusPicker.SelectedItem?.ToString() ?? "Todo",
			StartDate = _taskStartDate,
			EndDate = _taskEndDate,
			Progress = int.TryParse(PopupProgressEntry.Text, out var p) ? Math.Clamp(p, 0, 100) : 0
		};

		await _taskService.CreateTaskAsync(task);
		await SafeExecuteAsync(async () => { await _viewModel.LoadAsync(); await _viewModel.ApplyFilters(); });
		taskPopup.IsVisible = false;
	}

	private void CancelPopup_Clicked(object? sender, EventArgs e) => taskPopup.IsVisible = false;

	// ---------- View switching ----------

	private void ShowKanban_Clicked(object? sender, EventArgs e) => ShowView("kanban");
	private void ShowScheduler_Clicked(object? sender, EventArgs e) => ShowView("scheduler");
	private void ShowDataGrid_Clicked(object? sender, EventArgs e) => ShowView("datagrid");
	private void ShowGantt_Clicked(object? sender, EventArgs e) => ShowView("gantt");
	private void ExpandAll_Clicked(object? sender, EventArgs e)
	{
		GanttChart.ExpandAll();
		SetSelectedGanttButton(ExpandAllButton);
	}

	private void CollapseAll_Clicked(object? sender, EventArgs e)
	{
		GanttChart.CollapseAll();
		SetSelectedGanttButton(CollapseAllButton);
	}

	// The selection is explicit: it stays until another action, a project change or a tap on the chart clears it.
	private void SetSelectedGanttButton(SfButton? selected)
	{
		_selectedGanttButton = selected;
		UpdateGanttButtons();
	}

	// One place decides the look of both buttons from the selected, hovered and theme state.
	private void UpdateGanttButtons()
	{
		var dark = IsDarkTheme();
		var idleText = (Color)Application.Current!.Resources[dark ? "TextPrimaryDark" : "TextPrimaryLight"];
		var hoverText = Color.FromArgb(dark ? "#60A5FA" : "#0F6CBD");
		foreach (var button in new[] { ExpandAllButton, CollapseAllButton })
		{
			var selected = button == _selectedGanttButton;
			button.Background = new SolidColorBrush(selected ? Color.FromArgb(dark ? "#2A2D36" : "#F0F0F0") : Colors.Transparent);
			button.Stroke = Color.FromArgb(dark ? "#818CF8" : "#1F2937");
			button.StrokeThickness = selected ? 1 : 0;
			button.TextColor = button == _hoveredGanttButton ? hoverText : idleText;
		}
	}

	private void WireGanttActions()
	{
		// A project change clears the highlight and returns the hierarchy to its default expanded state once the new rows are bound.
		ProjectComboBox.SelectionChanged += (_, _) =>
		{
			_selectedGanttButton = null;
			_expandOnGanttRefresh = true;
			UpdateGanttButtons();
		};
		// RefreshAsync rebuilds the chart from the bound rows and completes after the rebuild, with every task expanded.
		_viewModel.PropertyChanged += (_, e) =>
		{
			if (e.PropertyName == nameof(TasksViewModel.GanttTasks) && _expandOnGanttRefresh)
			{
				_expandOnGanttRefresh = false;
				_ = GanttChart.RefreshAsync();
			}
		};

		// Pointer recognizers do not consume the press, so rows, expanders and taskbars keep their own gestures.
		var pressRecognizer = new PointerGestureRecognizer();
		pressRecognizer.PointerPressed += (_, _) => SetSelectedGanttButton(null);
		ganttView.GestureRecognizers.Add(pressRecognizer);

		foreach (var button in new[] { ExpandAllButton, CollapseAllButton })
		{
			var pointer = new PointerGestureRecognizer();
			pointer.PointerEntered += (_, _) => { _hoveredGanttButton = button; UpdateGanttButtons(); };
			pointer.PointerExited += (_, _) => { _hoveredGanttButton = null; UpdateGanttButtons(); };
			button.GestureRecognizers.Add(pointer);
		}
	}

	private static bool IsDarkTheme() => Application.Current?.RequestedTheme == AppTheme.Dark;

	private void ShowView(string view)
	{
		_selectedView = view;
		kanbanView.IsVisible = view == "kanban";
		schedulerView.IsVisible = view == "scheduler";
		dataGridView.IsVisible = view == "datagrid";
		ganttView.IsVisible = view == "gantt";
		SetSelectedSidebar(view);
	}

	private void SetSelectedSidebar(string selected)
	{
		Apply(KanbanFrame, KanbanIcon, KanbanLabel, selected == "kanban");
		Apply(SchedulerFrame, SchedulerIcon, SchedulerLabel, selected == "scheduler");
		Apply(DataGridFrame, DataGridIcon, DataGridLabel, selected == "datagrid");
		Apply(GanttFrame, GanttIcon, GanttLabel, selected == "gantt");

		static void Apply(Border frame, Microsoft.Maui.Controls.Shapes.Path icon, Label label, bool active)
		{
			var idle = (Brush)Application.Current!.Resources["NavIdleBrush"];
			var on = (Brush)Application.Current!.Resources["NavActiveBrush"];
			frame.BackgroundColor = active ? Color.FromArgb("#4F46E5") : Colors.Transparent;
			icon.Stroke = active ? on : idle;
			label.TextColor = active ? Colors.White : Color.FromArgb("#9CA3AF");
		}
	}

	// Fit the four columns to the host width; below the minimum, the board scrolls horizontally inside SfKanban.
	private void KanbanHost_SizeChanged(object? sender, EventArgs e)
	{
		if (kanbanView.Width <= 0) return;
		var min = DeviceInfo.Idiom == DeviceIdiom.Phone ? 250 : 190;
		var width = Math.Max(min, Math.Floor((kanbanView.Width - 24) / 4));
		KanbanBoard.MinimumColumnWidth = min;
		KanbanBoard.MaximumColumnWidth = width;
		KanbanBoard.ColumnWidth = width;
	}

	private void RequestedThemeChanged()
	{
		(Application.Current as App)?.ApplySyncfusionTheme();
		UpdateGanttButtons();
	}
}
