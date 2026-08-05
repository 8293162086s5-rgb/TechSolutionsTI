using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class CategoriaServicio
    {
        [Key]
        public int CategoriaId { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de {1} caracteres.")]
        [Display(Name = "Nombre de Categoría")]
        public string NombreCategoria { get; set; }

        [StringLength(255, ErrorMessage = "La descripción no puede tener más de {1} caracteres.")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La prioridad por defecto es obligatoria.")]
        [StringLength(20, ErrorMessage = "La prioridad no puede tener más de {1} caracteres.")]
        [Display(Name = "Prioridad por Defecto")]
        public string PrioridadDefault { get; set; }

        [Required(ErrorMessage = "El tiempo de respuesta es obligatorio.")]
        [Range(1, 720, ErrorMessage = "El tiempo de respuesta debe estar entre {1} y {2} horas.")]
        [Display(Name = "Tiempo de Respuesta (horas)")]
        public int TiempoRespuestaHoras { get; set; }

        [StringLength(20, ErrorMessage = "El estado no puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Activo";

        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Debe seleccionar el usuario que registra la categoría.")]
        [Display(Name = "Usuario que Registró")]
        public int UsuarioRegistro { get; set; }

        [ForeignKey("UsuarioRegistro")]
        public Usuario? Usuario { get; set; }

        public ICollection<Ticket>? Tickets { get; set; }
    }
}
