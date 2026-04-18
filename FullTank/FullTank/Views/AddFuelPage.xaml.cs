using FullTank.Models;
using FullTank.Services;

namespace FullTank.Views;

public partial class AddFuelPage : ContentPage
{
    DatabaseService _db = new DatabaseService();

    public AddFuelPage()
    {
        InitializeComponent();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // 🔹 VALIDACIÓN VACÍOS
        if (string.IsNullOrWhiteSpace(LitersEntry.Text) ||
            string.IsNullOrWhiteSpace(PriceEntry.Text) ||
            string.IsNullOrWhiteSpace(OdometerEntry.Text))
        {
            await DisplayAlert("Error", "Todos los campos son obligatorios", "OK");
            return;
        }

        // 🔹 PARSEAR
        bool isLitersValid = double.TryParse(LitersEntry.Text, out double input);
        bool isPriceValid = double.TryParse(PriceEntry.Text, out double price);
        bool isOdometerValid = double.TryParse(OdometerEntry.Text, out double odometer);

        if (!isLitersValid || !isPriceValid || !isOdometerValid)
        {
            await DisplayAlert("Error", "Ingrese números válidos", "OK");
            return;
        }

        // 🔹 VALIDAR > 0
        if (input <= 0 || price <= 0 || odometer <= 0)
        {
            await DisplayAlert("Error", "Los valores deben ser mayores que 0", "OK");
            return;
        }

        // 🔹 CONVERSIÓN (galón → litro)
        double liters = UnitPicker.SelectedIndex == 1 ? input * 3.785 : input;

        // 🔹 OBTENER REGISTROS
        var records = await _db.GetFuelRecords();

        double lastKm = records.Count > 0 ? records.Last().Odometer : odometer;

        // 🔹 VALIDAR KM
        if (records.Count > 0 && odometer <= lastKm)
        {
            await DisplayAlert("Error", "El kilometraje debe ser mayor al anterior", "OK");
            return;
        }

        // 🔹 CÁLCULOS
        double distance = records.Count > 0 ? odometer - lastKm : 0;
        double consumption = distance > 0 ? distance / liters : 0;

        // 🔹 VALIDAR CONSUMO REALISTA
        if (consumption != 0 && (consumption < 2 || consumption > 30))
        {
            await DisplayAlert("Error", "Consumo fuera de rango realista", "OK");
            return;
        }

        // 🔹 CREAR REGISTRO
        var record = new FuelRecord
        {
            Date = DateTime.Now,
            Liters = liters,
            Price = price,
            Odometer = odometer,
            Distance = distance,
            Consumption = consumption
        };

        await _db.AddFuelRecord(record);

        // MENSAJE 
        await DisplayAlert("Guardado", $"Consumo: {consumption:F2} km/L", "OK");

        // LIMPIAR CAMPOS
        LitersEntry.Text = "";
        PriceEntry.Text = "";
        OdometerEntry.Text = "";

        // 🔥 UX PRO: VOLVER ATRÁS
        await Navigation.PopAsync();
    }
}