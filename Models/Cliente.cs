using System.ComponentModel.DataAnnotations;

namespace TechSolutionsTI.Models
{
    public class Cliente
    {
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "El RNC es obligatorio.")]
        [StringLength(20, ErrorMessage = "El RNC no puede tener más de {1} caracteres.")]
        [Display(Name = "RNC")]
        public string Rnc { get; set; }

        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        [StringLength(150, ErrorMessage = "El nombre no puede tener más de {1} caracteres.")]
        [Display(Name = "Nombre del Cliente")]
        public string NombreCliente { get; set; }

        [Required(ErrorMessage = "El tipo de cliente es obligatorio.")]
        [StringLength(50, ErrorMessage = "El tipo de cliente no puede tener más de {1} caracteres.")]
        [Display(Name = "Tipo de Cliente")]
        public string TipoCliente { get; set; }

        [Required(ErrorMessage = "La dirección principal es obligatoria.")]
        [StringLength(200, ErrorMessage = "La dirección no puede tener más de {1} caracteres.")]
        [Display(Name = "Dirección Principal")]
        public string DireccionPrincipal { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(20, ErrorMessage = "El teléfono no puede tener más de {1} caracteres.")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El correo corporativo es obligatorio.")]
        [StringLength(150, ErrorMessage = "El correo no puede tener más de {1} caracteres.")]
        [Display(Name = "Correo Corporativo")]
        [EmailAddress(ErrorMessage = "Debe ingresar un correo electrónico válido.")]
        public string CorreoCorporativo { get; set; }

        [Display(Name = "Fecha de Registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [StringLength(20, ErrorMessage = "El estado no puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Activo";

        public ICollection<SucursalCliente>? Sucursales { get; set; }
        public ICollection<ActivoTecnologico>? ActivosTecnologicos { get; set; }
        public ICollection<Ticket>? Tickets { get; set; }
    }
}
