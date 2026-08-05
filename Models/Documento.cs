using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechSolutionsTI.Models
{
    public class Documento
    {
        public int DocumentoId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "El nombre del documento es obligatorio.")]
        [StringLength(150, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Nombre del Documento")]
        public string NombreDocumento { get; set; }

        [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
        [StringLength(50, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Tipo de Documento")]
        public string TipoDocumento { get; set; }

        [Required(ErrorMessage = "La ruta del archivo es obligatoria.")]
        [StringLength(255, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Ruta del Archivo")]
        public string RutaArchivo { get; set; }

        [Display(Name = "Fecha de Subida")]
        public DateTime FechaSubida { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Debe seleccionar el usuario que sube el documento.")]
        [Display(Name = "Usuario")]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "La versión del documento es obligatoria.")]
        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        [Display(Name = "Versión")]
        public string VersionDocumento { get; set; } = "1.0";

        [StringLength(20, ErrorMessage = "No puede tener más de {1} caracteres.")]
        public string Estado { get; set; } = "Activo";

        [ForeignKey("ClienteId")]
        public Cliente? Cliente { get; set; }

        [ForeignKey("UsuarioId")]
        public Usuario? Usuario { get; set; }
    }
}
