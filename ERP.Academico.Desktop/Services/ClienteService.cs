using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using ERP.Academico.Desktop.Data;
using ERP.Academico.Desktop.Models;
using Microsoft.EntityFrameworkCore;

// AJUSTAR: copia el namespace y la forma de crear el contexto de UsuarioService.cs / VentaService.cs.
namespace ERP.Academico.Desktop.Services
{
    public class ClienteService
    {
        // AJUSTAR: si ErpDbContext necesita opciones o se obtiene de otra forma
        // (inyección, fábrica), usa la misma que UsuarioService.
        private static ErpDbContext CrearContexto() => new ErpDbContext();

        public List<Cliente> Listar(string? filtro = null)
        {
            using var db = CrearContexto();
            var q = db.Clientes.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro))
            {
                var f = filtro.Trim().ToLower();
                q = q.Where(c => c.Nombre.ToLower().Contains(f)
                              || (c.Telefono ?? "").Contains(f)
                              || (c.Correo ?? "").ToLower().Contains(f));
            }
            return q.OrderBy(c => c.Nombre).ToList();
        }

        // Devuelve null si es válido, o el mensaje de error.
        public string? Validar(Cliente cliente)
        {
            var nombre = cliente.Nombre?.Trim() ?? "";
            if (nombre.Length == 0) return "El nombre es obligatorio.";

            var correo = cliente.Correo?.Trim() ?? "";
            if (correo.Length > 0)
            {
                try { _ = new MailAddress(correo); }
                catch { return "El correo no tiene un formato válido."; }
            }

            var tel = cliente.Telefono?.Trim() ?? "";
            if (tel.Length > 0 && !tel.All(ch => char.IsDigit(ch) || "+- ()".Contains(ch)))
                return "El teléfono solo puede contener números y + - ( ).";

            using var db = CrearContexto();
            bool duplicado = db.Clientes.Any(c => c.Id != cliente.Id &&
                (c.Nombre.ToLower() == nombre.ToLower() ||
                 (correo != "" && c.Correo != null && c.Correo.ToLower() == correo.ToLower())));
            if (duplicado) return "Ya existe un cliente con ese nombre o correo.";

            return null;
        }

        // Cada método devuelve null si salió bien, o el mensaje de error.
        public string? Agregar(Cliente cliente)
        {
            var error = Validar(cliente);
            if (error != null) return error;

            using var db = CrearContexto();
            db.Clientes.Add(new Cliente
            {
                Nombre = cliente.Nombre.Trim(),
                Telefono = cliente.Telefono?.Trim(),
                Correo = cliente.Correo?.Trim(),
                Direccion = cliente.Direccion?.Trim()
            });
            db.SaveChanges();
            return null;
        }

        public string? Modificar(Cliente cliente)
        {
            var error = Validar(cliente);
            if (error != null) return error;

            using var db = CrearContexto();
            var existente = db.Clientes.Find(cliente.Id);
            if (existente == null) return "El cliente ya no existe.";

            existente.Nombre = cliente.Nombre.Trim();
            existente.Telefono = cliente.Telefono?.Trim();
            existente.Correo = cliente.Correo?.Trim();
            existente.Direccion = cliente.Direccion?.Trim();
            db.SaveChanges();
            return null;
        }

        public string? Eliminar(int id)
        {
            using var db = CrearContexto();
            var existente = db.Clientes.Find(id);
            if (existente == null) return "El cliente ya no existe.";

            db.Clientes.Remove(existente);
            db.SaveChanges();
            return null;
        }
    }
}
