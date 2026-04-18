using FullTank.Views;

namespace FullTank;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(AddFuelPage), typeof(AddFuelPage));
        Routing.RegisterRoute(nameof(FuelHistoryPage), typeof(FuelHistoryPage));
        Routing.RegisterRoute(nameof(DashboardPage), typeof(DashboardPage));
    }
}