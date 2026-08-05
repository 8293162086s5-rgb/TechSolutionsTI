using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class ProblemaAdicionalTicket
    {
        [Key]
        public int ProblemaId { get; set; }

        [Required(ErrorMessage = "Debe indicar a qué ticket pertenece.")]
        public int TicketId { get; set; }

        [Required(ErrorMessage = "La descripción del problema es obligatoria.")]
        [StringLength(255, ErrorMessage = "La descripción no puede tener más de {1} caracteres.")]
        [Display(Name = "Descripción del Problema")]
        public string Descripcion { get; set; }

        [Display(Name = "Fecha Agregado")]
        public DateTime FechaAgregado { get; set; } = DateTime.Now;

        [Display(Name = "Resuelto")]
        public bool Resuelto { get; set; } = false;

        [Display(Name = "Fecha de Resolución")]
        public DateTime? FechaResuelto { get; set; }

        [ForeignKey("TicketId")]
        public Ticket? Ticket { get; set; }
    }
}
