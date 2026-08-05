using System.ComponentModel.DataAnnotations;

namespace TechSolutionsTI.Models
{
    public class Tecnico
    {
        public int TecnicoId { get; set; }

        [Required(ErrorMessage = "El código de técnico es obligatorio.")]
        [StringLength(20, ErrorMessage = "El código no puede tener más de {1} caracteres.")]
        [Display(Name = "Código de Técnico")]
        public string CodigoTecnico { get; set; }

        [Required(ErrorMessage = "Los nombres son obligatorios.")]
        [StringLength(100, ErrorMessage = "Los nombres no pueden tener más de {1} caracteres.")]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "Los apellidos son obligatorios.")]
        [StringLength(100, ErrorMessage = "Los apellidos no pueden tener más de {1} caracteres.")]
        public string Apellidos { get; set; }

        [Required(ErrorMessage = "La cédula es obligatoria.")]
        [StringLength(20, ErrorMessage = "La cédula no puede tener más de {1} caracteres.")]
        [Display(Name = "Cédula")]
        public string Cedula { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(20, ErrorMessage = "El teléfono no puede tener más de {1} caracteres.")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [StringLength(150, ErrorMessage = "El correo no puede tener más de {1} caracteres.")]
        [EmailAddress(ErrorMessage = "Debe ingresar un correo electrónico válido.")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "La especialidad es obligatoria.")]
        [StringLength(100, ErrorMessage = "La especialidad no puede tener más de {1} caracteres.")]
        public string Especialidad { get; set; }

        [StringLength(20, ErrorMessage = "El estado no puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Activo";

        public ICollection<AsignacionTicket>? Asignaciones { get; set; }
    }
}
