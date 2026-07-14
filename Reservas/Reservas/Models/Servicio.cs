namespace Reservas.Models
{
    public class Servicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public decimal Precio { get; set; }
        public int DuracionMinutos { get; set; }
        public List<Reserva> Reservas { get; set; } = new();
    }
}
