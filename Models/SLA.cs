using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class SLA
    {
        public int SLAId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un contrato.")]
        [Display(Name = "Contrato")]
        public int ContratoId { get; set; }

        [Required(ErrorMessage = "El nombre del SLA es obligatorio.")]
        [StringLength(100, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Nombre del SLA")]
        public string NombreSLA { get; set; }

        [Required(ErrorMessage = "El tiempo de respuesta es obligatorio.")]
        [Range(1, 720, ErrorMessage = "Debe estar entre {1} y {2} horas.")]
        [Display(Name = "Tiempo de Respuesta (horas)")]
        public int TiempoRespuesta { get; set; }

        [Required(ErrorMessage = "El tiempo de resolución es obligatorio.")]
        [Range(1, 720, ErrorMessage = "Debe estar entre {1} y {2} horas.")]
        [Display(Name = "Tiempo de Resolución (horas)")]
        public int TiempoResolucion { get; set; }

        [Required(ErrorMessage = "El nivel de criticidad es obligatorio.")]
        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Nivel de Criticidad")]
        public string NivelCriticidad { get; set; }

        [Range(0, 9999999, ErrorMessage = "La penalidad debe ser un valor positivo.")]
        public decimal? Penalidad { get; set; }

        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Activo";

        [StringLength(255, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string? Observaciones { get; set; }

        [ForeignKey("ContratoId")]
        public ContratoServicio? Contrato { get; set; }
    }
}
