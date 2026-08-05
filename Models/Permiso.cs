using System.ComponentModel.DataAnnotations;

namespace TechSolutionsTI.Models
{
    public class Permiso
    {
        public int PermisoId { get; set; }

        [Required(ErrorMessage = "El nombre del permiso es obligatorio.")]
        [StringLength(100, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Nombre del Permiso")]
        public string NombrePermiso { get; set; }

        [Required(ErrorMessage = "El módulo es obligatorio.")]
        [StringLength(100, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Modulo { get; set; }

        [Required(ErrorMessage = "La acción es obligatoria.")]
        [StringLength(50, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Accion { get; set; }

        [StringLength(255, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string? Descripcion { get; set; }

        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public bool Estado { get; set; } = true;
    }
}
