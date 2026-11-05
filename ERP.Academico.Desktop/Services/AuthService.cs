
using System;
using System.Security.Cryptography;
using ERP.Academico.Desktop.Data;
using ERP.Academico.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP.Academico.Desktop.Services
{
    public class AuthService
    {
        public Usuario? IniciarSesion(
            string nombreUsuario,
            string contrasena)
        {
            using var db = new ErpDbContext();

            string usuarioNormalizado =
                nombreUsuario.Trim().ToLowerInvariant();

            Usuario? usuario = db.Usuarios
                .AsNoTracking()
                .FirstOrDefault(u =>
                    u.NombreUsuario.ToLower() ==
                    usuarioNormalizado &&
                    u.Activo);

            if (usuario == null)
            {
                return null;
            }

            byte[] salt = Convert.FromBase64String(
                usuario.ContrasenaSalt);

            byte[] hashGuardado = Convert.FromBase64String(
                usuario.ContrasenaHash);

            byte[] hashIngresado =
                Rfc2898DeriveBytes.Pbkdf2(
                    contrasena,
                    salt,
                    600000,
                    HashAlgorithmName.SHA256,
                    32);

            bool correcto =
                CryptographicOperations.FixedTimeEquals(
                    hashGuardado,
                    hashIngresado);

            return correcto ? usuario : null;
        }
    }
}
