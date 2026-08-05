using System.ComponentModel.DataAnnotations;

namespace TechSolutionsTI.Models
{
    public class EmpresaSoporte
    {
        [Key]
        public int EmpresaId { get; set; }

        [Required(ErrorMessage = "El nombre de la empresa es obligatorio.")]
        [StringLength(150, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Nombre de la Empresa")]
        public string NombreEmpresa { get; set; }

        [Required(ErrorMessage = "El RNC es obligatorio.")]
        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "RNC")]
        public string Rnc { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(200, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [StringLength(150, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [EmailAddress(ErrorMessage = "Debe ingresar un correo electrónico válido.")]
        public string Correo { get; set; }

        [StringLength(150, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Sitio Web")]
        public string? SitioWeb { get; set; }

        [StringLength(255)]
        public string? Logo { get; set; }

        [Display(Name = "Fecha de Registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
