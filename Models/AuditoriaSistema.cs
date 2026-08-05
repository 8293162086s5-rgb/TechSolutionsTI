using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class AuditoriaSistema
    {
        [Key]
        public int AuditoriaId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un usuario.")]
        [Display(Name = "Usuario")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "La tabla afectada es obligatoria.")]
        [StringLength(100, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Tabla Afectada")]
        public string TablaAfectada { get; set; }

        [Required(ErrorMessage = "El ID del registro es obligatorio.")]
        [Display(Name = "ID del Registro")]
        public int RegistroId { get; set; }

        [Required(ErrorMessage = "La acción realizada es obligatoria.")]
        [StringLength(50, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Acción Realizada")]
        public string AccionRealizada { get; set; }

        [Display(Name = "Valores Anteriores")]
        public string? ValoresAnteriores { get; set; }

        [Display(Name = "Valores Nuevos")]
        public string? ValoresNuevos { get; set; }

        [Display(Name = "Fecha y Hora")]
        public DateTime FechaHora { get; set; } = DateTime.Now;

        [StringLength(50)]
        [Display(Name = "Dirección IP")]
        public string? DireccionIP { get; set; }

        [ForeignKey("UsuarioId")]
        public Usuario? Usuario { get; set; }
    }
}
