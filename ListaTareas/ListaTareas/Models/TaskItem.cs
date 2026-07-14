using System.ComponentModel.DataAnnotations;

namespace ListaTareas.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título de la tarea es obligatorio.")]
        [Display(Name = "Tarea")]
        public string Title { get; set; } = string.Empty; 

        [Display(Name = "Completada")]
        public bool IsCompleted { get; set; }
    }
}
