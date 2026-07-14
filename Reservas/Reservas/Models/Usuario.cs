namespace Reservas.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public List<Reserva> Reservas { get; set; } = new();

    }
}
