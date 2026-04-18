using FullTank.Models;
using FullTank.Services;

namespace FullTank.Views;

public partial class FuelHistoryPage : ContentPage
{
    DatabaseService _db = new DatabaseService();

    public FuelHistoryPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadData();
    }

    private async Task LoadData()
    {
        FuelList.ItemsSource = await _db.GetFuelRecords();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var record = button?.BindingContext as FuelRecord;

        if (record == null)
            return;

        bool confirm = await DisplayAlert("Confirmar", "¿Eliminar este registro?", "Sí", "No");

        if (!confirm)
            return;

        await _db.DeleteFuelRecord(record);

        await LoadData(); // 🔥 refresca automáticamente
    }
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}