using System.ComponentModel.DataAnnotations;

namespace Calendario.Models
{
    public class Evento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;
        [StringLength(500)]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria")]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "La fecha de fin es obligatoria")]
        public DateTime FechaFin { get; set; }

        [StringLength(100)]
        public string? Lugar { get; set; }

        public bool TieneRecordatorio { get; set; }

        public DateTime? FechaRecordatorio { get; set; }

        public string? Color { get; set; }
    }
}
