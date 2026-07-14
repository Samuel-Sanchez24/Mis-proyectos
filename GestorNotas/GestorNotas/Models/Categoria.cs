using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestorNotas.Models
{
    public class Categoria
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        public List<Nota> Notas { get; set; } = new List<Nota>();
    }
}