using DepositConnect.Services;

namespace DepositConnect.Views;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(Routes.OpenChoose, typeof(OpenChoosePage));
        Routing.RegisterRoute(Routes.OpenPlan, typeof(OpenPlanPage));
        Routing.RegisterRoute(Routes.OpenCreated, typeof(OpenCreatedPage));
    }
}
