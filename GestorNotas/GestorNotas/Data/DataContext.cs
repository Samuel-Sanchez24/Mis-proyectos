using GestorNotas.Models;
using Microsoft.EntityFrameworkCore;

namespace GestorNotas.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Nota> Notas { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
    }
}