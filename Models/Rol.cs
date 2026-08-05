using System.ComponentModel.DataAnnotations;

namespace TechSolutionsTI.Models
{
    public class Rol
    {
        public int RolId { get; set; }

        [Required(ErrorMessage = "El nombre del rol es obligatorio.")]
        [StringLength(50, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Nombre del Rol")]
        public string NombreRol { get; set; }

        [StringLength(255, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string? Descripcion { get; set; }

        [Required]
        [Range(1, 10, ErrorMessage = "El nivel de acceso debe estar entre {1} y {2}.")]
        [Display(Name = "Nivel de Acceso")]
        public int NivelAcceso { get; set; } = 1;

        [Display(Name = "Puede Crear")]
        public bool PuedeCrear { get; set; }

        [Display(Name = "Puede Modificar")]
        public bool PuedeModificar { get; set; }

        [Display(Name = "Puede Eliminar")]
        public bool PuedeEliminar { get; set; }

        [Display(Name = "Puede Consultar")]
        public bool PuedeConsultar { get; set; } = true;

        public ICollection<UsuarioRol>? UsuariosAsignados { get; set; }
    }
}
