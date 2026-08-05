using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class DetalleTicket
    {
        [Key]
        public int DetalleId { get; set; }

        [Required(ErrorMessage = "Debe indicar a qué ticket pertenece.")]
        [Display(Name = "Ticket")]
        public int TicketId { get; set; }

        [Display(Name = "Fecha del Detalle")]
        public DateTime FechaDetalle { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "El comentario es obligatorio.")]
        [Display(Name = "Comentario")]
        public string Comentario { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el usuario que registra el detalle.")]
        [Display(Name = "Usuario")]
        public int UsuarioId { get; set; }

        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Estado Anterior")]
        public string? EstadoAnterior { get; set; }

        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Estado Nuevo")]
        public string? EstadoNuevo { get; set; }

        [Display(Name = "Visible para el Cliente")]
        public bool VisibleCliente { get; set; } = true;

        [StringLength(50)]
        [Display(Name = "Dirección IP")]
        public string? DireccionIP { get; set; }

        [ForeignKey("TicketId")]
        public Ticket? Ticket { get; set; }

        [ForeignKey("UsuarioId")]
        public Usuario? Usuario { get; set; }
    }
}
