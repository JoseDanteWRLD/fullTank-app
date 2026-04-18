using SQLite;

namespace FullTank.Models
{
    public class FuelRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public double Liters { get; set; }
        public double Price { get; set; }
        public double Odometer { get; set; }
        public double Distance { get; set; }
        public double Consumption { get; set; }
    }
}