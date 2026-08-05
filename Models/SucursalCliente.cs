using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class SucursalCliente
    {
        [Key]
        public int SucursalId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "El código de sucursal es obligatorio.")]
        [StringLength(20, ErrorMessage = "El código no puede tener más de {1} caracteres.")]
        [Display(Name = "Código de Sucursal")]
        public string CodigoSucursal { get; set; }

        [Required(ErrorMessage = "El nombre de la sucursal es obligatorio.")]
        [StringLength(150, ErrorMessage = "El nombre no puede tener más de {1} caracteres.")]
        [Display(Name = "Nombre de Sucursal")]
        public string NombreSucursal { get; set; }

        [Required(ErrorMessage = "La provincia es obligatoria.")]
        [StringLength(100, ErrorMessage = "La provincia no puede tener más de {1} caracteres.")]
        public string Provincia { get; set; }

        [Required(ErrorMessage = "El municipio es obligatorio.")]
        [StringLength(100, ErrorMessage = "El municipio no puede tener más de {1} caracteres.")]
        public string Municipio { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(200, ErrorMessage = "La dirección no puede tener más de {1} caracteres.")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(20, ErrorMessage = "El teléfono no puede tener más de {1} caracteres.")]
        public string Telefono { get; set; }

        [StringLength(20, ErrorMessage = "El estado no puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Activo";

        [ForeignKey("ClienteId")]
        public Cliente? Cliente { get; set; }

        public ICollection<ActivoTecnologico>? ActivosTecnologicos { get; set; }
        public ICollection<Ticket>? Tickets { get; set; }
    }
}
