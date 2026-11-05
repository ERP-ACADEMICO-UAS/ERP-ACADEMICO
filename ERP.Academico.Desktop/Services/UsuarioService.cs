
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using ERP.Academico.Desktop.Data;
using ERP.Academico.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP.Academico.Desktop.Services
{
    public class UsuarioService
    {
        public List<Usuario> ObtenerUsuarios()
        {
            using var db = new ErpDbContext();

            return db.Usuarios
                .AsNoTracking()
                .OrderBy(u => u.Nombre)
                .ToList();
        }

        public void CrearUsuario(
            string nombre,
            string nombreUsuario,
            string contrasena,
            string rol)
        {
            nombre = nombre.Trim();
            nombreUsuario = nombreUsuario.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrEmpty(contrasena))
            {
                throw new Exception(
                    "Completa todos los campos.");
            }

            if (nombre.Length > 120 ||
                nombreUsuario.Length > 50)
            {
                throw new Exception(
                    "El nombre o usuario es demasiado largo.");
            }

            if (rol != "Administrador" && rol != "Usuario")
            {
                throw new Exception("Selecciona un rol válido.");
            }

            using var db = new ErpDbContext();

            if (db.Usuarios.Any(u =>
                u.NombreUsuario.ToLower() == nombreUsuario))
            {
                throw new Exception(
                    "Ese nombre de usuario ya existe.");
            }

            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                contrasena,
                salt,
                600000,
                HashAlgorithmName.SHA256,
                32);

            var usuario = new Usuario
            {
                Nombre = nombre,
                NombreUsuario = nombreUsuario,
                ContrasenaSalt = Convert.ToBase64String(salt),
                ContrasenaHash = Convert.ToBase64String(hash),
                Rol = rol,
                Activo = true
            };

            db.Usuarios.Add(usuario);
            db.SaveChanges();
        }

        public void CambiarEstado(int id, int administradorActualId)
        {
            if (id == administradorActualId)
            {
                throw new Exception(
                    "No puedes desactivar tu propia cuenta.");
            }

            using var db = new ErpDbContext();

            var usuario = db.Usuarios.Find(id);

            if (usuario == null)
            {
                throw new Exception("El usuario no existe.");
            }

            if (usuario.Activo &&
                usuario.Rol == "Administrador" &&
                db.Usuarios.Count(u =>
                    u.Rol == "Administrador" && u.Activo) <= 1)
            {
                throw new Exception(
                    "Debe existir al menos un administrador activo.");
            }

            usuario.Activo = !usuario.Activo;
            db.SaveChanges();
        }
    }
}
