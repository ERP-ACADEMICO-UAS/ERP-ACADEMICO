using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ERP.Academico.Desktop.Models;
using ERP.Academico.Desktop.Services;

namespace ERP.Academico.Desktop.Views
{
    public partial class ComprasWindow : Window
    {
        private readonly CompraService compraService = new();

        private readonly ObservableCollection<DetalleCompra>
            carrito = new();

        public ComprasWindow()
        {
            InitializeComponent();

            TablaDetalle.ItemsSource = carrito;

            CargarProveedores();
            CargarProductos();
            ActualizarTotal();
        }

        private void CargarProveedores()
        {
            var proveedores = compraService.ObtenerProveedores();

            CmbProveedores.ItemsSource = proveedores;

            LblProveedores.Text = proveedores.Count == 0
                ? "No hay proveedores. Regístralos en el módulo Proveedores."
                : "";
        }

        private void CargarProductos()
        {
            var productos = compraService.ObtenerProductos();

            CmbProductos.ItemsSource = productos;

            if (productos.Count > 0)
                CmbProductos.SelectedIndex = 0;
            else
                LblProducto.Text = "No hay productos registrados.";
        }

        private void CmbProductos_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (LblProducto == null || TxtCosto == null)
                return;

            if (CmbProductos.SelectedItem is Producto producto)
            {
                LblProducto.Text =
                    $"Código: {producto.Codigo}  |  " +
                    $"Precio de venta: {producto.Precio:C2}  |  " +
                    $"Existencias actuales: {producto.Existencias}";

                TxtCosto.Text = producto.Precio.ToString(
                    CultureInfo.CurrentCulture);
            }
            else
            {
                LblProducto.Text = "Selecciona un producto.";
            }
        }

        private void BtnAgregar_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (CmbProductos.SelectedItem is not Producto producto)
            {
                MessageBox.Show("Selecciona un producto.");
                return;
            }

            if (!int.TryParse(TxtCantidad.Text, out int cantidad)
                || cantidad <= 0)
            {
                MessageBox.Show(
                    "Escribe una cantidad válida mayor que cero.");
                return;
            }

            if (!decimal.TryParse(
                    TxtCosto.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal costo) ||
                costo < 0 ||
                costo > 999999999.99m ||
                decimal.Round(costo, 2) != costo)
            {
                MessageBox.Show(
                    "Escribe un costo válido, con máximo dos decimales.");
                return;
            }

            var existente = carrito.FirstOrDefault(d =>
                d.ProductoId == producto.Id &&
                d.PrecioUnitario == costo);

            if (existente != null)
            {
                long cantidadTotal =
                    (long)existente.Cantidad + cantidad;

                if (cantidadTotal > int.MaxValue)
                {
                    MessageBox.Show("La cantidad es demasiado grande.");
                    return;
                }

                int posicion = carrito.IndexOf(existente);

                carrito[posicion] = new DetalleCompra
                {
                    ProductoId = producto.Id,
                    NombreProducto = producto.Nombre,
                    Cantidad = (int)cantidadTotal,
                    PrecioUnitario = costo,
                    Subtotal = costo * cantidadTotal
                };
            }
            else
            {
                carrito.Add(new DetalleCompra
                {
                    ProductoId = producto.Id,
                    NombreProducto = producto.Nombre,
                    Cantidad = cantidad,
                    PrecioUnitario = costo,
                    Subtotal = costo * cantidad
                });
            }

            TxtCantidad.Text = "1";
            ActualizarTotal();
        }

        private void BtnQuitar_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (TablaDetalle.SelectedItem is not DetalleCompra detalle)
            {
                MessageBox.Show("Selecciona un producto de la compra.");
                return;
            }

            carrito.Remove(detalle);
            ActualizarTotal();
        }

        private void BtnLimpiar_Click(
            object sender,
            RoutedEventArgs e)
        {
            carrito.Clear();
            CmbProveedores.SelectedIndex = -1;
            TxtCantidad.Text = "1";
            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            decimal total = carrito.Sum(d => d.Subtotal);

            LblTotal.Text = total.ToString(
                "C2",
                CultureInfo.CurrentCulture);
        }

        private void BtnRegistrar_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (CmbProveedores.SelectedItem is not Proveedor proveedor)
            {
                MessageBox.Show("Selecciona un proveedor.");
                return;
            }

            if (carrito.Count == 0)
            {
                MessageBox.Show(
                    "Agrega productos antes de confirmar la compra.");
                return;
            }

            decimal total = carrito.Sum(d => d.Subtotal);

            var confirmacion = MessageBox.Show(
                $"¿Confirmas registrar esta compra?\n\n" +
                $"Proveedor: {proveedor.Nombre}\n" +
                $"Productos: {carrito.Count}\n" +
                $"Total: {total:C2}",
                "Confirmar compra",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmacion != MessageBoxResult.Yes)
                return;

            BtnRegistrar.IsEnabled = false;

            try
            {
                var detalles = carrito.Select(d => new DetalleCompra
                {
                    ProductoId = d.ProductoId,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario
                }).ToList();

                int compraId = compraService.RegistrarCompra(
                    proveedor.Id,
                    detalles);

                MessageBox.Show(
                    $"Compra #{compraId} registrada correctamente.\n" +
                    $"Total: {total:C2}\n\n" +
                    "Las existencias fueron actualizadas.",
                    "Compra registrada",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                carrito.Clear();
                CmbProveedores.SelectedIndex = -1;
                TxtCantidad.Text = "1";

                CargarProductos();
                ActualizarTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo registrar la compra.\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                BtnRegistrar.IsEnabled = true;
            }
        }
    }
}