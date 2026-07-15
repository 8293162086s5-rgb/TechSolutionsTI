using System.ComponentModel.DataAnnotations;

namespace TechSolutionsTI.Models
{
    public class Tecnico
    {
        public int TecnicoId { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Código de Técnico")]
        public string CodigoTecnico { get; set; }

        [Required, StringLength(100)]
        public string Nombres { get; set; }

        [Required, StringLength(100)]
        public string Apellidos { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Cédula")]
        public string Cedula { get; set; }

        [Required, StringLength(20)]
        public string Telefono { get; set; }

        [Required, StringLength(150)]
        [EmailAddress]
        public string Correo { get; set; }

        [Required, StringLength(100)]
        public string Especialidad { get; set; }

        [StringLength(20)]
        public string Estado { get; set; } = "Activo";

        public ICollection<AsignacionTicket>? Asignaciones { get; set; }
    }
}