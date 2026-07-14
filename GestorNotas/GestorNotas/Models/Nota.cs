using System;
using System.ComponentModel.DataAnnotations;

namespace GestorNotas.Models
{
    public class Nota
    {
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Contenido { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Required]
        public int CategoriaId { get; set; }

        public Categoria? Categoria { get; set; }
    }
}