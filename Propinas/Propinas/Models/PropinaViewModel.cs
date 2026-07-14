using System.ComponentModel.DataAnnotations;

namespace Propinas.Models
{
    public class PropinaViewModel
    {
        [Required(ErrorMessage = "El monto de la cuenta es obligatorio")]
        [Range(1, double.MaxValue, ErrorMessage = "El monto debe ser mayor que 0")]
        public decimal MontoCuenta { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un porcentaje de propina")]
        [Range(1, 100, ErrorMessage = "El porcentaje debe estar entre 1 y 100")]
        public decimal PorcentajePropina { get; set; }

        public decimal ValorPropina { get; set; }

        public decimal TotalPagar { get; set; }
    }
}
