
using System;
using System.Collections.Generic;
using System.Linq;
using ERP.Academico.Desktop.Data;
using ERP.Academico.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP.Academico.Desktop.Services
{
    public class VentaService
    {
        public List<Producto> ObtenerProductos()
        {
            using var db = new ErpDbContext();

            return db.Productos
                .AsNoTracking()
                .Where(p => p.Existencias > 0)
                .OrderBy(p => p.Nombre)
                .ToList();
        }

        public List<Venta> ObtenerVentas()
        {
            using var db = new ErpDbContext();

            return db.Ventas
                .AsNoTracking()
                .Include(v => v.Detalles)
                .OrderByDescending(v => v.Fecha)
                .ToList();
        }

        public int RegistrarVenta(
            int usuarioId,
            string nombreCliente,
            List<DetalleVenta> productos,
            int? clienteId = null)
        {
            if (usuarioId <= 0)
                throw new Exception(
                    "El usuario no es válido.");

            if (productos == null ||
                productos.Count == 0)
                throw new Exception(
                    "Agrega al menos un producto.");

            using var db = new ErpDbContext();

            using var transaccion =
                db.Database.BeginTransaction();

            try
            {
                var usuario = db.Usuarios
                    .FirstOrDefault(u =>
                        u.Id == usuarioId &&
                        u.Activo);

                if (usuario == null)
                    throw new Exception(
                        "El usuario no está activo.");

                if (clienteId.HasValue)
                {
                    var clienteRegistrado = db.Clientes
                        .Find(clienteId.Value);

                    if (clienteRegistrado == null)
                        throw new Exception(
                            "El cliente seleccionado ya no existe.");

                    nombreCliente = clienteRegistrado.Nombre;
                }

var venta = new Venta
                {
                    Fecha = DateTime.Now,
                    UsuarioId = usuarioId,
                    ClienteId = clienteId,
                    NombreCliente =
                        string.IsNullOrWhiteSpace(nombreCliente)
                        ? "Público general"
                        : nombreCliente.Trim()
                };

                var productosAgrupados = productos
                    .GroupBy(p => p.ProductoId)
                    .Select(g => new
                    {
                        ProductoId = g.Key,
                        Cantidad = g.Sum(p => p.Cantidad)
                    })
                    .ToList();

                foreach (var item in productosAgrupados)
                {
                    if (item.Cantidad <= 0)
                        throw new Exception(
                            "La cantidad debe ser mayor que cero.");

                    var producto = db.Productos
                        .FirstOrDefault(p =>
                            p.Id == item.ProductoId);

                    if (producto == null)
                        throw new Exception(
                            "Uno de los productos no existe.");

                    if (producto.Existencias < item.Cantidad)
                        throw new Exception(
                            $"No hay suficientes existencias de " +
                            $"{producto.Nombre}.");

                    decimal subtotal =
                        producto.Precio * item.Cantidad;

                    venta.Detalles.Add(
                        new DetalleVenta
                        {
                            ProductoId = producto.Id,
                            NombreProducto = producto.Nombre,
                            Cantidad = item.Cantidad,
                            PrecioUnitario = producto.Precio,
                            Subtotal = subtotal
                        });

                    producto.Existencias -= item.Cantidad;
                    venta.Total += subtotal;
                }

                db.Ventas.Add(venta);

                db.SaveChanges();

                transaccion.Commit();

                return venta.Id;
            }
            catch
            {
                transaccion.Rollback();
                throw;
            }
        }
    }
}

