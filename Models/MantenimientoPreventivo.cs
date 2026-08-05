using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class MantenimientoPreventivo
    {
        [Key]
        public int PreventivoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un activo tecnológico.")]
        [Display(Name = "Activo Tecnológico")]
        public int ActivoId { get; set; }

        [Required(ErrorMessage = "La fecha programada es obligatoria.")]
        [Display(Name = "Fecha Programada")]
        public DateTime FechaProgramada { get; set; }

        [Display(Name = "Fecha Realizada")]
        public DateTime? FechaRealizada { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un técnico.")]
        [Display(Name = "Técnico")]
        public int TecnicoId { get; set; }

        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Programado";

        [StringLength(100, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string? Resultado { get; set; }

        [StringLength(255, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string? Observaciones { get; set; }

        [ForeignKey("ActivoId")]
        public ActivoTecnologico? Activo { get; set; }

        [ForeignKey("TecnicoId")]
        public Tecnico? Tecnico { get; set; }
    }
}
