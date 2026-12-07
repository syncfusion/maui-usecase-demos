namespace DepositConnect.Services;

public static class Routes
{
    public const string Hub = "hub";
    public const string OpenChoose = "open/choose";
    public const string OpenPlan = "open/plan";
    public const string OpenCreated = "open/created";
    public const string Settings = "settings";
    public const string Profile = "profile";
    public const string Details = "details";
}

public interface INavigationService
{
    Task GoToAsync(string route);

    Task BackAsync();
}

/// <summary>
/// The only navigation entry point used by view models.
/// </summary>
public sealed class NavigationService : INavigationService
{
    public Task GoToAsync(string route) =>
        Shell.Current.GoToAsync(route);

    public Task BackAsync() =>
        Shell.Current.GoToAsync("..");
}
