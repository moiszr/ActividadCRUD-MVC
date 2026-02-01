using System.ComponentModel.DataAnnotations;

namespace ActividadCRUD.Models // <--- IMPORTANTE QUE DIGA ESTO
{
    public class Tarea
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debes ponerle un título a la tarea")]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Display(Name = "Completada")]
        public bool EstaCompletada { get; set; }
    }
}