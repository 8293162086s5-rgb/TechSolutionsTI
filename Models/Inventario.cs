using System.ComponentModel.DataAnnotations;

namespace TechSolutionsTI.Models
{
    public class Inventario
    {
        public int InventarioId { get; set; }

        [Required(ErrorMessage = "El código del artículo es obligatorio.")]
        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Código de Artículo")]
        public string CodigoArticulo { get; set; }

        [Required(ErrorMessage = "El nombre del artículo es obligatorio.")]
        [StringLength(150, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Nombre del Artículo")]
        public string NombreArticulo { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria.")]
        [StringLength(100, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Categoria { get; set; }

        [Required]
        [Range(0, 100000, ErrorMessage = "Debe ser un valor positivo.")]
        [Display(Name = "Cantidad Disponible")]
        public int CantidadDisponible { get; set; }

        [Required]
        [Range(0, 100000, ErrorMessage = "Debe ser un valor positivo.")]
        [Display(Name = "Stock Mínimo")]
        public int StockMinimo { get; set; }

        [StringLength(100, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string? Ubicacion { get; set; }

        [Display(Name = "Fecha de Actualización")]
        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Activo";

        public ICollection<Repuesto>? Repuestos { get; set; }
    }
}
