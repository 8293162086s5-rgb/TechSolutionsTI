using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class Notificacion
    {
        public int NotificacionId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un usuario.")]
        [Display(Name = "Usuario")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(150, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "El mensaje es obligatorio.")]
        [StringLength(500, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Mensaje { get; set; }

        [Display(Name = "Fecha de Envío")]
        public DateTime FechaEnvio { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El tipo de notificación es obligatorio.")]
        [StringLength(50, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Tipo de Notificación")]
        public string TipoNotificacion { get; set; }

        public bool Leida { get; set; } = false;

        [Required(ErrorMessage = "La prioridad es obligatoria.")]
        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Prioridad { get; set; } = "Media";

        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Activo";

        [ForeignKey("UsuarioId")]
        public Usuario? Usuario { get; set; }
    }
}
