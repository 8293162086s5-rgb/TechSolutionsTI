using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    // Tabla puente (N:M) entre Usuario y Rol
    public class UsuarioRol
    {
        public int UsuarioRolId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un usuario.")]
        [Display(Name = "Usuario")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un rol.")]
        [Display(Name = "Rol")]
        public int RolId { get; set; }

        [Display(Name = "Fecha de Asignación")]
        public DateTime FechaAsignacion { get; set; } = DateTime.Now;

        [Display(Name = "Asignado Por")]
        public int? AsignadoPor { get; set; }

        public bool Estado { get; set; } = true;

        [StringLength(255, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string? Observacion { get; set; }

        [ForeignKey("UsuarioId")]
        public Usuario? Usuario { get; set; }

        [ForeignKey("RolId")]
        public Rol? Rol { get; set; }

        [ForeignKey("AsignadoPor")]
        public Usuario? UsuarioQueAsigno { get; set; }
    }
}
