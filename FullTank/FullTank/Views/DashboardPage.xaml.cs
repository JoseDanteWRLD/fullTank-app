using FullTank.Models;
using FullTank.Services;
using Microcharts;
using Microcharts.Maui;
using SkiaSharp;

namespace FullTank.Views;

public partial class DashboardPage : ContentPage
{
    DatabaseService _db = new DatabaseService();

    public DashboardPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var records = await _db.GetFuelRecords();

        if (records.Count < 2)
        {
            await DisplayAlert("Info", "No hay suficientes datos", "OK");
            return;
        }

        var entries = new List<ChartEntry>();

        foreach (var r in records)
        {
            entries.Add(new ChartEntry((float)r.Consumption)
            {
                Label = r.Date.ToString("dd/MM"),
                ValueLabel = $"{r.Consumption:F1}",
                Color = GetColor(r.Consumption)
            });
        }

        // 📊 GRAFICO PRO
        ChartView.Chart = new LineChart
        {
            Entries = entries,
            LineMode = LineMode.Spline,
            LineSize = 5,
            PointMode = PointMode.Circle,
            PointSize = 8,
            BackgroundColor = SKColors.Transparent,
            AnimationDuration = TimeSpan.FromMilliseconds(800)
        };

        // 📈 PROMEDIO REALISTA
        double avg = records.Average(x => x.Consumption);

        // 💰 TOTAL GASTADO
        double total = records.Sum(x => x.Price);

        AvgLabel.Text = $"Promedio: {avg:F2} km/L";
        TotalLabel.Text = $"Gastado: RD${total:F2}";
    }

    // 🎨 COLOR DINÁMICO SEGÚN CONSUMO
    private SKColor GetColor(double consumption)
    {
        if (consumption < 5)
            return SKColor.Parse("#FF3B30"); // rojo
        else if (consumption < 10)
            return SKColor.Parse("#FF9500"); // naranja
        else
            return SKColor.Parse("#34C759"); // verde
    }
}