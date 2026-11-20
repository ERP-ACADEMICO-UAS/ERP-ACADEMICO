
using System;
using System.Security.Cryptography;
using ERP.Academico.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP.Academico.Desktop.Data
{
    public static class DatabaseInitializer
    {
        public static void Inicializar()
        {
            using var db = new ErpDbContext();
            db.Database.Migrate();
        }
        public static void CrearAdministradorInicial(
            string contrasena)
        {
            using var db = new ErpDbContext();

            if (db.Usuarios.AnyAsync().GetAwaiter()
                .GetResult())
            {
                return;
            }

            byte[] salt =
                RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                contrasena,
                salt,
                600000,
                HashAlgorithmName.SHA256,
                32);

            db.Usuarios.Add(new Usuario
            {
                Nombre = "Administrador",
                NombreUsuario = "admin",
                ContrasenaSalt =
                    Convert.ToBase64String(salt),
                ContrasenaHash =
                    Convert.ToBase64String(hash),
                Rol = "Administrador",
                Activo = true
            });

            db.SaveChanges();
        }
    }
}
