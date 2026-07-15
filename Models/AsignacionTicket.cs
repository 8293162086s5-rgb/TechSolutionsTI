using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class AsignacionTicket
    {
        [Key]
        public int AsignacionId { get; set; }

        [Required]
        [Display(Name = "Ticket")]
        public int TicketId { get; set; }

        [Required]
        [Display(Name = "Técnico")]
        public int TecnicoId { get; set; }

        [Display(Name = "Fecha de Asignación")]
        public DateTime FechaAsignacion { get; set; } = DateTime.Now;

        [Display(Name = "Fecha de Aceptación")]
        public DateTime? FechaAceptacion { get; set; }

        [Display(Name = "Fecha de Cierre")]
        public DateTime? FechaCierre { get; set; }

        [StringLength(20)]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(255)]
        public string? Observaciones { get; set; }

        [ForeignKey("TicketId")]
        public Ticket? Ticket { get; set; }

        [ForeignKey("TecnicoId")]
        public Tecnico? Tecnico { get; set; }
    }
}