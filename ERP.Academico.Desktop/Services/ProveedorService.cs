using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using ERP.Academico.Desktop.Data;
using ERP.Academico.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP.Academico.Desktop.Services
{
    public class ProveedorService
    {
        public List<Proveedor> Listar(string? texto = null)
        {
            using var db = new ErpDbContext();
            var consulta = db.Proveedores.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(texto))
            {
                string patron = $"%{texto.Trim()}%";
                consulta = consulta.Where(p =>
                    EF.Functions.Like(p.Nombre, patron) ||
                    EF.Functions.Like(p.Telefono, patron) ||
                    EF.Functions.Like(p.Correo, patron) ||
                    EF.Functions.Like(p.Direccion, patron));
            }

            return consulta.OrderBy(p => p.Nombre).ToList();
        }

        public string? Agregar(Proveedor proveedor)
        {
            Normalizar(proveedor);
            string? error = Validar(proveedor);
            if (error != null) return error;

            try
            {
                using var db = new ErpDbContext();
                db.Proveedores.Add(proveedor);
                db.SaveChanges();
                return null;
            }
            catch (Exception ex)
            {
                return "No se pudo guardar el proveedor. " + ex.Message;
            }
        }

        public string? Modificar(Proveedor datos)
        {
            Normalizar(datos);
            string? error = Validar(datos);
            if (error != null) return error;

            try
            {
                using var db = new ErpDbContext();
                var existente = db.Proveedores.Find(datos.Id);
                if (existente == null) return "El proveedor ya no existe.";

                existente.Nombre = datos.Nombre;
                existente.Telefono = datos.Telefono;
                existente.Correo = datos.Correo;
                existente.Direccion = datos.Direccion;

                db.SaveChanges();
                return null;
            }
            catch (Exception ex)
            {
                return "No se pudo actualizar el proveedor. " + ex.Message;
            }
        }

        public string? Eliminar(int id)
        {
            try
            {
                using var db = new ErpDbContext();
                var existente = db.Proveedores.Find(id);
                if (existente == null) return "El proveedor ya no existe.";

                db.Proveedores.Remove(existente);
                db.SaveChanges();
                return null;
            }
            catch (Exception ex)
            {
                return "No se pudo eliminar el proveedor. " + ex.Message;
            }
        }

        private static void Normalizar(Proveedor p)
        {
            p.Nombre = (p.Nombre ?? "").Trim();
            p.Telefono = string.IsNullOrWhiteSpace(p.Telefono) ? null : p.Telefono.Trim();
            p.Correo = string.IsNullOrWhiteSpace(p.Correo) ? null : p.Correo.Trim();
            p.Direccion = string.IsNullOrWhiteSpace(p.Direccion) ? null : p.Direccion.Trim();
        }

        private static string? Validar(Proveedor p)
        {
            if (string.IsNullOrWhiteSpace(p.Nombre))
                return "El nombre es obligatorio.";
            if (p.Nombre.Length > 120)
                return "El nombre no puede pasar de 120 caracteres.";
            if (p.Telefono != null && p.Telefono.Length > 20)
                return "El teléfono no puede pasar de 20 caracteres.";
            if (p.Correo != null &&
                (p.Correo.Length > 120 || !MailAddress.TryCreate(p.Correo, out _)))
                return "Escribe un correo válido (máximo 120 caracteres).";
            if (p.Direccion != null && p.Direccion.Length > 200)
                return "La dirección no puede pasar de 200 caracteres.";
            return null;
        }
    }
}