using GestorGastos.Models;
using Microsoft.EntityFrameworkCore;

namespace GestorGastos.Data
{
    public class AppDataContext : DbContext
    {
        public AppDataContext(DbContextOptions<AppDataContext> options) : base(options)
        {
        }

        public DbSet<GastosViewModel> Gastos { get; set; }
    }
}