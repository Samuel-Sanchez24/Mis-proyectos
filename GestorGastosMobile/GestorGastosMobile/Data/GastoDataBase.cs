using GestorGastosMobile.Models;
using SQLite;

namespace GestorGastosMobile.Data
{
    public class GastoDatabase
    {
        private readonly SQLiteAsyncConnection _database;

        public GastoDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Gasto>().Wait();
        }

        public Task<List<Gasto>> ObtenerGastosAsync()
        {
            return _database.Table<Gasto>()
                .OrderByDescending(g => g.Fecha)
                .ToListAsync();
        }

        public Task<Gasto?> ObtenerGastoPorIdAsync(int id)
        {
            return _database.Table<Gasto>()
                .Where(g => g.Id == id)
                .FirstOrDefaultAsync();
        }

        public Task<int> GuardarGastoAsync(Gasto gasto)
        {
            if (gasto.Id != 0)
            {
                return _database.UpdateAsync(gasto);
            }

            return _database.InsertAsync(gasto);
        }

        public Task<int> EliminarGastoAsync(Gasto gasto)
        {
            return _database.DeleteAsync(gasto);
        }

        public async Task<List<Gasto>> ObtenerGastosPorMesAsync(int mes, int anio)
        {
            var gastos = await ObtenerGastosAsync();

            return gastos
                .Where(g => g.Fecha.Month == mes && g.Fecha.Year == anio)
                .OrderByDescending(g => g.Fecha)
                .ToList();
        }
    }
}