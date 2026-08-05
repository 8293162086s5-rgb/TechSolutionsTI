using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class UsoRepuesto
    {
        public int UsoRepuestoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un ticket.")]
        [Display(Name = "Ticket")]
        public int TicketId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un repuesto.")]
        [Display(Name = "Repuesto")]
        public int RepuestoId { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "Debe ser un valor entre {1} y {2}.")]
        [Display(Name = "Cantidad Utilizada")]
        public int CantidadUtilizada { get; set; } = 1;

        [Display(Name = "Fecha de Uso")]
        public DateTime FechaUso { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Debe seleccionar un técnico.")]
        [Display(Name = "Técnico")]
        public int TecnicoId { get; set; }

        [Range(0, 9999999, ErrorMessage = "Debe ser un valor positivo.")]
        [Display(Name = "Costo Total")]
        public decimal CostoTotal { get; set; }

        [StringLength(255, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string? Observaciones { get; set; }

        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Registrado";

        [ForeignKey("TicketId")]
        public Ticket? Ticket { get; set; }

        [ForeignKey("RepuestoId")]
        public Repuesto? Repuesto { get; set; }

        [ForeignKey("TecnicoId")]
        public Tecnico? Tecnico { get; set; }
    }
}
