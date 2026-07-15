using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class SucursalCliente
    {
        [Key]
        public int SucursalId { get; set; }

        [Required]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Código de Sucursal")]
        public string CodigoSucursal { get; set; }

        [Required, StringLength(150)]
        [Display(Name = "Nombre de Sucursal")]
        public string NombreSucursal { get; set; }

        [Required, StringLength(100)]
        public string Provincia { get; set; }

        [Required, StringLength(100)]
        public string Municipio { get; set; }

        [Required, StringLength(200)]
        public string Direccion { get; set; }

        [Required, StringLength(20)]
        public string Telefono { get; set; }

        [StringLength(20)]
        public string Estado { get; set; } = "Activo";

        [ForeignKey("ClienteId")]
        public Cliente? Cliente { get; set; }

        public ICollection<ActivoTecnologico>? ActivosTecnologicos { get; set; }
        public ICollection<Ticket>? Tickets { get; set; }
    }
}