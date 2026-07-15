using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class CategoriaServicio
    {
        [Key]
        public int CategoriaId { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Nombre de Categoría")]
        public string NombreCategoria { get; set; }

        [StringLength(255)]
        public string? Descripcion { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Prioridad por Defecto")]
        public string PrioridadDefault { get; set; }

        [Required]
        [Display(Name = "Tiempo de Respuesta (horas)")]
        public int TiempoRespuestaHoras { get; set; }

        [StringLength(20)]
        public string Estado { get; set; } = "Activo";

        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Usuario que Registró")]
        public int UsuarioRegistro { get; set; }

        [ForeignKey("UsuarioRegistro")]
        public Usuario? Usuario { get; set; }

        public ICollection<Ticket>? Tickets { get; set; }
    }
}