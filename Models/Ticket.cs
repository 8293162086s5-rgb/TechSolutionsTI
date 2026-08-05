using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class Ticket
    {
        public int TicketId { get; set; }

        [Required(ErrorMessage = "El número de ticket es obligatorio.")]
        [StringLength(20, ErrorMessage = "El número de ticket no puede tener más de {1} caracteres.")]
        [Display(Name = "Número de Ticket")]
        public string NumeroTicket { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una sucursal.")]
        [Display(Name = "Sucursal")]
        public int SucursalId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una categoría.")]
        [Display(Name = "Categoría")]
        public int CategoriaId { get; set; }

        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "La prioridad es obligatoria.")]
        [StringLength(20, ErrorMessage = "La prioridad no puede tener más de {1} caracteres.")]
        public string Prioridad { get; set; }

        [StringLength(20, ErrorMessage = "El estado no puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Abierto";

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        public string Descripcion { get; set; }

        [ForeignKey("ClienteId")]
        public Cliente? Cliente { get; set; }

        [ForeignKey("SucursalId")]
        public SucursalCliente? Sucursal { get; set; }

        [ForeignKey("CategoriaId")]
        public CategoriaServicio? Categoria { get; set; }

        public ICollection<AsignacionTicket>? Asignaciones { get; set; }

        // Problemas adicionales del mismo tipo agregados manualmente a este ticket
        public ICollection<ProblemaAdicionalTicket>? ProblemasAdicionales { get; set; }
    }
}
