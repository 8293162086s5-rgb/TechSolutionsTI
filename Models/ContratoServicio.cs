using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class ContratoServicio
    {
        [Key]
        public int ContratoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "El número de contrato es obligatorio.")]
        [StringLength(30, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Número de Contrato")]
        public string NumeroContrato { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Inicio")]
        public DateTime FechaInicio { get; set; }

        [Required(ErrorMessage = "La fecha de fin es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Fin")]
        public DateTime FechaFin { get; set; }

        [Required(ErrorMessage = "El monto mensual es obligatorio.")]
        [Range(0, 9999999, ErrorMessage = "El monto debe ser un valor positivo.")]
        [Display(Name = "Monto Mensual")]
        public decimal MontoMensual { get; set; }

        [Required(ErrorMessage = "El tipo de contrato es obligatorio.")]
        [StringLength(50, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Tipo de Contrato")]
        public string TipoContrato { get; set; }

        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Activo";

        [StringLength(255, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string? Observaciones { get; set; }

        [ForeignKey("ClienteId")]
        public Cliente? Cliente { get; set; }

        public ICollection<SLA>? AcuerdosSLA { get; set; }
    }
}
