using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class AsignacionTicket
    {
        [Key]
        public int AsignacionId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un ticket.")]
        [Display(Name = "Ticket")]
        public int TicketId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un técnico.")]
        [Display(Name = "Técnico")]
        public int TecnicoId { get; set; }

        [Display(Name = "Fecha de Asignación")]
        public DateTime FechaAsignacion { get; set; } = DateTime.Now;

        [Display(Name = "Fecha de Aceptación")]
        public DateTime? FechaAceptacion { get; set; }

        [Display(Name = "Fecha de Cierre")]
        public DateTime? FechaCierre { get; set; }

        [StringLength(20, ErrorMessage = "El estado no puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(255, ErrorMessage = "Las observaciones no pueden tener más de {1} caracteres.")]
        public string? Observaciones { get; set; }

        [ForeignKey("TicketId")]
        public Ticket? Ticket { get; set; }

        [ForeignKey("TecnicoId")]
        public Tecnico? Tecnico { get; set; }
    }
}
