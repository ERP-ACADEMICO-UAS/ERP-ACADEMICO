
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

            db.Database.EnsureCreated();

            // Tabla de usuarios
            db.Database.ExecuteSqlRaw("""
                CREATE TABLE IF NOT EXISTS Usuarios (
                    Id INTEGER NOT NULL
                        CONSTRAINT PK_Usuarios
                        PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL,
                    NombreUsuario TEXT NOT NULL,
                    ContrasenaHash TEXT NOT NULL,
                    ContrasenaSalt TEXT NOT NULL,
                    Rol TEXT NOT NULL,
                    Activo INTEGER NOT NULL DEFAULT 1
                );
                """);

            db.Database.ExecuteSqlRaw("""
                CREATE UNIQUE INDEX IF NOT EXISTS
                IX_Usuarios_NombreUsuario
                ON Usuarios (NombreUsuario);
                """);

            // Tabla principal de ventas
            db.Database.ExecuteSqlRaw("""
                CREATE TABLE IF NOT EXISTS Ventas (
                    Id INTEGER NOT NULL
                        CONSTRAINT PK_Ventas
                        PRIMARY KEY AUTOINCREMENT,
                    Fecha TEXT NOT NULL,
                    UsuarioId INTEGER NOT NULL,
                    NombreCliente TEXT NOT NULL,
                    Total REAL NOT NULL
                );
                """);

            // Productos incluidos en cada venta
            db.Database.ExecuteSqlRaw("""
                CREATE TABLE IF NOT EXISTS DetallesVenta (
                    Id INTEGER NOT NULL
                        CONSTRAINT PK_DetallesVenta
                        PRIMARY KEY AUTOINCREMENT,
                    VentaId INTEGER NOT NULL,
                    ProductoId INTEGER NOT NULL,
                    NombreProducto TEXT NOT NULL,
                    Cantidad INTEGER NOT NULL,
                    PrecioUnitario REAL NOT NULL,
                    Subtotal REAL NOT NULL,
                    CONSTRAINT FK_DetallesVenta_Ventas
                        FOREIGN KEY (VentaId)
                        REFERENCES Ventas (Id)
                        ON DELETE CASCADE
                );
                """);

            db.Database.ExecuteSqlRaw("""
                CREATE INDEX IF NOT EXISTS
                IX_DetallesVenta_VentaId
                ON DetallesVenta (VentaId);
                """);

            db.Database.ExecuteSqlRaw("""
                CREATE INDEX IF NOT EXISTS
                IX_DetallesVenta_ProductoId
                ON DetallesVenta (ProductoId);
                """);

            // Clientes
            db.Database.ExecuteSqlRaw("""
                CREATE TABLE IF NOT EXISTS Clientes (
                    Id INTEGER NOT NULL
                        CONSTRAINT PK_Clientes
                        PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL,
                    Telefono TEXT NULL,
                    Correo TEXT NULL,
                    Direccion TEXT NULL
                );
                """);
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
