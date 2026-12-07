using DepositConnect.Services;
using DepositConnect.Views;

namespace DepositConnect;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(Routes.OpenChoose, typeof(OpenChoosePage));
        Routing.RegisterRoute(Routes.OpenPlan, typeof(OpenPlanPage));
        Routing.RegisterRoute(Routes.OpenCreated, typeof(OpenCreatedPage));
        Routing.RegisterRoute(Routes.Details, typeof(DepositDetailsPage));
    }
}
