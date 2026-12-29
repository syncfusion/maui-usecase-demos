using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SOPQualityManagement.Controls;
using SOPQualityManagement.Services;

namespace SOPQualityManagement.ViewModels;

public sealed partial class NavItem : ObservableObject
{
    public NavItem(string title, string icon, string route)
    {
        Title = title;
        Icon = icon;
        Route = route;
    }

    public string Title { get; }
    public string Icon { get; }
    public string Route { get; }

    [ObservableProperty]
    private bool _isActive;
}

/// <summary>The sidebar: the six navigation items, with the current page highlighted.</summary>
public sealed partial class ShellViewModel : ObservableObject
{
    private readonly NavigationService _navigation;

    public ShellViewModel(NavigationService navigation)
    {
        _navigation = navigation;
        _navigation.Navigated += (_, _) => UpdateActive();
        UpdateActive();
    }

    public IReadOnlyList<NavItem> Items { get; } =
    [
        new("Dashboard", Icons.Dashboard, Routes.Dashboard),
        new("Upload SOP", Icons.UploadFile, Routes.Upload),
        new("SOP Editor", Icons.EditNote, Routes.Editor),
        new("Review & Approval", Icons.RateReview, Routes.Review),
        new("Sign & Publish", Icons.Draw, Routes.Publish),
        new("Audit Timeline", Icons.History, Routes.Timeline)
    ];

    [RelayCommand]
    private Task Navigate(NavItem item) => _navigation.GoToAsync(item.Route);

    private void UpdateActive()
    {
        foreach (var item in Items)
        {
            item.IsActive = item.Route == _navigation.CurrentRoute;
        }
    }
}
