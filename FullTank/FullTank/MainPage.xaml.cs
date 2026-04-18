using FullTank.Views;

namespace FullTank;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // 🔥 Animación del logo
        await LogoImage.ScaleTo(1.1, 400);
        await LogoImage.ScaleTo(1, 400);
    }

    private async void OnAddFuelClicked(object sender, EventArgs e)
    {
        await AnimateButton((Button)sender);
        await Shell.Current.GoToAsync("AddFuelPage");
    }

    private async void OnHistoryClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new FuelHistoryPage());
    }

    private async void OnDashboardClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DashboardPage());
    }
    private async Task AnimateButton(Button btn)
    {
        await btn.ScaleTo(0.95, 100);
        await btn.ScaleTo(1, 100);
    }
}
