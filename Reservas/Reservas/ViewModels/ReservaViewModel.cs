using Reservas.Models;

namespace Reservas.ViewModels
{
    public class ReservaViewModel
    {
        public Reserva Reserva { get; set; } = new Reserva();

        public List<Usuario> Usuarios { get; set; } = new List<Usuario>();

        public List<Servicio> Servicios { get; set; } = new List<Servicio>();
    }
}
