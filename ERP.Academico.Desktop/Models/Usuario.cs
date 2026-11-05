
namespace ERP.Academico.Desktop.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = "";

        public string NombreUsuario { get; set; } = "";

        public string ContrasenaHash { get; set; } = "";

        public string ContrasenaSalt { get; set; } = "";

        public string Rol { get; set; } = "Usuario";

        public bool Activo { get; set; } = true;
    }
}
