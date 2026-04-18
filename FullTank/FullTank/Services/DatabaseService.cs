using SQLite;
using FullTank.Models;

namespace FullTank.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        public async Task Init()
        {
            if (_database != null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "fulltank.db");
            _database = new SQLiteAsyncConnection(dbPath);

            await _database.CreateTableAsync<FuelRecord>();
        }

        public async Task<List<FuelRecord>> GetFuelRecords()
        {
            await Init();
            return await _database.Table<FuelRecord>()
                                  .OrderBy(x => x.Date)
                                  .ToListAsync();
        }

        public async Task AddFuelRecord(FuelRecord record)
        {
            await Init();
            await _database.InsertAsync(record);
        }

        public async Task DeleteFuelRecord(FuelRecord record)
        {
            await Init();
            await _database.DeleteAsync(record);
        }
    }
}