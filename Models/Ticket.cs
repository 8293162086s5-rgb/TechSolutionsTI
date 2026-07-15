using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class Ticket
    {
        public int TicketId { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Número de Ticket")]
        public string NumeroTicket { get; set; }

        [Required]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required]
        [Display(Name = "Sucursal")]
        public int SucursalId { get; set; }

        [Required]
        [Display(Name = "Categoría")]
        public int CategoriaId { get; set; }

        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Required, StringLength(20)]
        public string Prioridad { get; set; }

        [StringLength(20)]
        public string Estado { get; set; } = "Abierto";

        [Required]
        public string Descripcion { get; set; }

        [ForeignKey("ClienteId")]
        public Cliente? Cliente { get; set; }

        [ForeignKey("SucursalId")]
        public SucursalCliente? Sucursal { get; set; }

        [ForeignKey("CategoriaId")]
        public CategoriaServicio? Categoria { get; set; }

        public ICollection<AsignacionTicket>? Asignaciones { get; set; }
    }
}