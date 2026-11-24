using System.ComponentModel.DataAnnotations;

// AJUSTAR: si tus otros modelos (Usuario.cs, Producto.cs) usan otro namespace, copia el mismo.
namespace ERP.Academico.Desktop.Models
{
    public class Cliente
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
