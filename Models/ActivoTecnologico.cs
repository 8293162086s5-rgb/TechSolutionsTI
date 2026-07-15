using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class ActivoTecnologico
    {
        [Key]
        public int ActivoId { get; set; }

        [Required]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required]
        [Display(Name = "Sucursal")]
        public int SucursalId { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Código de Activo")]
        public string CodigoActivo { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "Tipo de Activo")]
        public string TipoActivo { get; set; }

        [Required, StringLength(50)]
        public string Marca { get; set; }

        [Required, StringLength(50)]
        public string Modelo { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "Número de Serie")]
        public string NumeroSerie { get; set; }

        [StringLength(20)]
        public string Estado { get; set; } = "Activo";

        [ForeignKey("ClienteId")]
        public Cliente? Cliente { get; set; }

        [ForeignKey("SucursalId")]
        public SucursalCliente? Sucursal { get; set; }
    }
}