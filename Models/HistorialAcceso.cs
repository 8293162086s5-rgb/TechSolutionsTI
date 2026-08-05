using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class HistorialAcceso
    {
        [Key]
        public int HistorialId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un usuario.")]
        [Display(Name = "Usuario")]
        public int UsuarioId { get; set; }

        [Display(Name = "Fecha y Hora de Ingreso")]
        public DateTime FechaHoraIngreso { get; set; } = DateTime.Now;

        [Display(Name = "Fecha y Hora de Salida")]
        public DateTime? FechaHoraSalida { get; set; }

        [StringLength(50)]
        [Display(Name = "Dirección IP")]
        public string? DireccionIP { get; set; }

        [StringLength(100)]
        public string? Navegador { get; set; }

        [StringLength(100)]
        [Display(Name = "Sistema Operativo")]
        public string? SistemaOperativo { get; set; }

        [Display(Name = "Acceso Exitoso")]
        public bool Exitoso { get; set; } = true;

        [StringLength(100)]
        public string? Ubicacion { get; set; }

        [ForeignKey("UsuarioId")]
        public Usuario? Usuario { get; set; }
    }
}
