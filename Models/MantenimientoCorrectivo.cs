using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class MantenimientoCorrectivo
    {
        [Key]
        public int CorrectivoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un activo tecnológico.")]
        [Display(Name = "Activo Tecnológico")]
        public int ActivoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un ticket.")]
        [Display(Name = "Ticket")]
        public int TicketId { get; set; }

        [Display(Name = "Fecha de Inicio")]
        public DateTime FechaInicio { get; set; } = DateTime.Now;

        [Display(Name = "Fecha de Finalización")]
        public DateTime? FechaFinalizacion { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un técnico.")]
        [Display(Name = "Técnico")]
        public int TecnicoId { get; set; }

        [Required(ErrorMessage = "El diagnóstico es obligatorio.")]
        public string Diagnostico { get; set; }

        [Display(Name = "Solución Aplicada")]
        public string? SolucionAplicada { get; set; }

        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "En Proceso";

        [ForeignKey("ActivoId")]
        public ActivoTecnologico? Activo { get; set; }

        [ForeignKey("TicketId")]
        public Ticket? Ticket { get; set; }

        [ForeignKey("TecnicoId")]
        public Tecnico? Tecnico { get; set; }
    }
}
