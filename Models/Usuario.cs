using System.ComponentModel.DataAnnotations;

namespace TechSolutionsTI.Models
{
    public class Usuario
    {
        public int UsuarioId { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "Nombre de Usuario")]
        public string NombreUsuario { get; set; }

        [Required, StringLength(255)]
        [Display(Name = "Contraseña")]
        public string ClaveHash { get; set; }

        [Required, StringLength(150)]
        [EmailAddress]
        public string Correo { get; set; }

        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Display(Name = "Último Acceso")]
        public DateTime? UltimoAcceso { get; set; }

        [Display(Name = "Intentos Fallidos")]
        public int IntentosFallidos { get; set; } = 0;

        [StringLength(20)]
        public string Estado { get; set; } = "Activo";

        [Display(Name = "Foto de Perfil")]
        public string? FotoPerfil { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Rol")]
        public string Rol { get; set; } = "Agente";

        public ICollection<CategoriaServicio>? CategoriasRegistradas { get; set; }
    }
}
