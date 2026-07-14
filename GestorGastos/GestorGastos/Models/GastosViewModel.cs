using System.ComponentModel.DataAnnotations;

namespace GestorGastos.Models
{
    public class GastosViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Descripcion { get; set; }

        [Required]
        public decimal Valor { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public string Categoria { get; set; }
    }
}
