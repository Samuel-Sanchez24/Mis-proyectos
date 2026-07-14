using Reservas.Models;

namespace Reservas.Data
{
    public class SeedData
    {
        public static void Inicializar(AppDbContext context)
        {
            if (!context.Servicios.Any())
            {
                context.Servicios.AddRange(
                    new Servicio
                    {
                        Nombre = "Corte de cabello",
                        Descripcion = "Servicio básico de barbería",
                        Precio = 25000,
                        DuracionMinutos = 30
                    },
                    new Servicio
                    {
                        Nombre = "Consulta médica",
                        Descripcion = "Consulta general",
                        Precio = 50000,
                        DuracionMinutos = 10
                    }
                );

                context.SaveChanges();
            }
        }
    }
}
