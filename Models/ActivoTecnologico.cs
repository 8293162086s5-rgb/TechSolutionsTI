using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class ActivoTecnologico
    {
        [Key]
        public int ActivoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una sucursal.")]
        [Display(Name = "Sucursal")]
        public int SucursalId { get; set; }

        [Required(ErrorMessage = "El código de activo es obligatorio.")]
        [StringLength(20, ErrorMessage = "El código no puede tener más de {1} caracteres.")]
        [Display(Name = "Código de Activo")]
        public string CodigoActivo { get; set; }

        [Required(ErrorMessage = "El tipo de activo es obligatorio.")]
        [StringLength(50, ErrorMessage = "El tipo no puede tener más de {1} caracteres.")]
        [Display(Name = "Tipo de Activo")]
        public string TipoActivo { get; set; }

        [Required(ErrorMessage = "La marca es obligatoria.")]
        [StringLength(50, ErrorMessage = "La marca no puede tener más de {1} caracteres.")]
        public string Marca { get; set; }

        [Required(ErrorMessage = "El modelo es obligatorio.")]
        [StringLength(50, ErrorMessage = "El modelo no puede tener más de {1} caracteres.")]
        public string Modelo { get; set; }

        [Required(ErrorMessage = "El número de serie es obligatorio.")]
        [StringLength(50, ErrorMessage = "El número de serie no puede tener más de {1} caracteres.")]
        [Display(Name = "Número de Serie")]
        public string NumeroSerie { get; set; }

        [StringLength(20, ErrorMessage = "El estado no puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Activo";

        [ForeignKey("ClienteId")]
        public Cliente? Cliente { get; set; }

        [ForeignKey("SucursalId")]
        public SucursalCliente? Sucursal { get; set; }
    }
}
