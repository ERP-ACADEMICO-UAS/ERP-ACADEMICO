using System.ComponentModel.DataAnnotations;

namespace ERP.Academico.Desktop.Models
{
    public class Proveedor
    {
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Telefono { get; set; }

        [MaxLength(120)]
        public string? Correo { get; set; }

        [MaxLength(200)]
        public string? Direccion { get; set; }
    }
}