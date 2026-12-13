using System;
using System.Collections.Generic;
using System.Linq;
using ERP.Academico.Desktop.Data;
using ERP.Academico.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP.Academico.Desktop.Services
{
    public class CompraService
    {
        public List<Proveedor> ObtenerProveedores()
        {
            using var db = new ErpDbContext();

            return db.Proveedores
                .AsNoTracking()
                .OrderBy(p => p.Nombre)
                .ToList();
        }

        public List<Producto> ObtenerProductos()
        {
            using var db = new ErpDbContext();

            return db.Productos
                .AsNoTracking()
                .OrderBy(p => p.Nombre)
                .ToList();
        }

        public int RegistrarCompra(
            int proveedorId,
            List<DetalleCompra> productos)
        {
            if (productos == null || productos.Count == 0)
                throw new InvalidOperationException(
                    "Agrega al menos un producto.");

            using var db = new ErpDbContext();

            using var transaccion =
                db.Database.BeginTransaction();

            try
            {
                var proveedor = db.Proveedores.Find(proveedorId);

                if (proveedor == null)
                    throw new InvalidOperationException(
                        "El proveedor seleccionado no existe.");

                var compra = new Compra
                {
                    Fecha = DateTime.Now,
                    ProveedorId = proveedor.Id
                };

                foreach (var item in productos)
                {
                    if (item.Cantidad <= 0)
                        throw new InvalidOperationException(
                            "La cantidad debe ser mayor que cero.");

                    if (item.PrecioUnitario < 0)
                        throw new InvalidOperationException(
                            "El costo no puede ser negativo.");

                    var producto = db.Productos.Find(item.ProductoId);

                    if (producto == null)
                        throw new InvalidOperationException(
                            "Uno de los productos no existe.");

                    if ((long)producto.Existencias + item.Cantidad
                        > int.MaxValue)
                        throw new InvalidOperationException(
                            $"La cantidad excede el límite de " +
                            $"existencias de {producto.Nombre}.");

                    decimal subtotal =
                        item.PrecioUnitario * item.Cantidad;

                    compra.Detalles.Add(new DetalleCompra
                    {
                        ProductoId = producto.Id,
                        NombreProducto = producto.Nombre,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = item.PrecioUnitario,
                        Subtotal = subtotal
                    });

                    producto.Existencias += item.Cantidad;
                    compra.Total += subtotal;
                }

                db.Compras.Add(compra);

                db.SaveChanges();

                transaccion.Commit();

                return compra.Id;
            }
            catch
            {
                transaccion.Rollback();
                throw;
            }
        }
    }
}