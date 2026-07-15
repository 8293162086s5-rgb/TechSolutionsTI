using System.ComponentModel.DataAnnotations;

namespace TechSolutionsTI.Models
{
    public class Cliente
    {
        public int ClienteId { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "RNC")]
        public string Rnc { get; set; }

        [Required, StringLength(150)]
        [Display(Name = "Nombre del Cliente")]
        public string NombreCliente { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "Tipo de Cliente")]
        public string TipoCliente { get; set; }

        [Required, StringLength(200)]
        [Display(Name = "Dirección Principal")]
        public string DireccionPrincipal { get; set; }

        [Required, StringLength(20)]
        public string Telefono { get; set; }

        [Required, StringLength(150)]
        [Display(Name = "Correo Corporativo")]
        [EmailAddress]
        public string CorreoCorporativo { get; set; }

        [Display(Name = "Fecha de Registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [StringLength(20)]
        public string Estado { get; set; } = "Activo";

        // Propiedades de navegación (opcionales, no se llenan desde el formulario)
        public ICollection<SucursalCliente>? Sucursales { get; set; }
        public ICollection<ActivoTecnologico>? ActivosTecnologicos { get; set; }
        public ICollection<Ticket>? Tickets { get; set; }
    }
}