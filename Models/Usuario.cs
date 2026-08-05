using System.ComponentModel.DataAnnotations;

namespace TechSolutionsTI.Models
{
    public class Usuario
    {
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        [StringLength(50, ErrorMessage = "El nombre de usuario no puede tener más de {1} caracteres.")]
        [Display(Name = "Nombre de Usuario")]
        public string NombreUsuario { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(255, ErrorMessage = "La contraseña no puede tener más de {1} caracteres.")]
        [Display(Name = "Contraseña")]
        public string ClaveHash { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [StringLength(150, ErrorMessage = "El correo no puede tener más de {1} caracteres.")]
        [EmailAddress(ErrorMessage = "Debe ingresar un correo electrónico válido.")]
        public string Correo { get; set; }

        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Display(Name = "Último Acceso")]
        public DateTime? UltimoAcceso { get; set; }

        [Display(Name = "Intentos Fallidos")]
        public int IntentosFallidos { get; set; } = 0;

        [StringLength(20, ErrorMessage = "El estado no puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Activo";

        [Display(Name = "Foto de Perfil")]
        public string? FotoPerfil { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un rol.")]
        [StringLength(20, ErrorMessage = "El rol no puede tener más de {1} caracteres.")]
        [Display(Name = "Rol")]
        public string Rol { get; set; } = "Agente";

        public ICollection<CategoriaServicio>? CategoriasRegistradas { get; set; }

        // Roles del catalogo detallado asignados a este usuario (N:M via UsuarioRol)
        public ICollection<UsuarioRol>? RolesAsignados { get; set; }
    }
}
