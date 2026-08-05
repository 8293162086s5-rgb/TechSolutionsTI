using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class Repuesto
    {
        public int RepuestoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el artículo de inventario.")]
        [Display(Name = "Artículo de Inventario")]
        public int InventarioId { get; set; }

        [Required(ErrorMessage = "El nombre del repuesto es obligatorio.")]
        [StringLength(150, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Nombre del Repuesto")]
        public string NombreRepuesto { get; set; }

        [Required(ErrorMessage = "La marca es obligatoria.")]
        [StringLength(50, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Marca { get; set; }

        [StringLength(100, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Modelo Compatible")]
        public string? ModeloCompatible { get; set; }

        [StringLength(50, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Número de Parte")]
        public string? NumeroParte { get; set; }

        [Required(ErrorMessage = "El precio de costo es obligatorio.")]
        [Range(0, 9999999, ErrorMessage = "Debe ser un valor positivo.")]
        [Display(Name = "Precio de Costo")]
        public decimal PrecioCosto { get; set; }

        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Activo";

        [StringLength(255, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string? Observaciones { get; set; }

        [ForeignKey("InventarioId")]
        public Inventario? Inventario { get; set; }
    }
}
