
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
    public partial class VentasWindow : Window
    {
        private readonly Usuario usuarioActual;
        private readonly VentaService ventaService = new();
        private readonly ClienteService clienteService = new();

        private readonly ObservableCollection<DetalleVenta>
            carrito = new();

        public VentasWindow(Usuario usuario)
        {
            InitializeComponent();

            usuarioActual = usuario ??
                throw new ArgumentNullException(nameof(usuario));

            LblVendedor.Text =
                $"Vendedor: {usuarioActual.Nombre}";

            TablaDetalle.ItemsSource = carrito;
            CargarClientes();

            CargarProductos();
            ActualizarTotal();
        }

                private void BtnHistorial_Click(
            object sender,
            RoutedEventArgs e)
        {
            var ventana = new HistorialVentasWindow
            {
                Owner = this
            };

            ventana.ShowDialog();
        }
        private void CargarClientes()
        {
            var clientes = clienteService.Listar();

            clientes.Insert(0, new Cliente
            {
                Id = 0,
                Nombre = "Público general"
            });

            CmbClientes.ItemsSource = clientes;
            CmbClientes.SelectedIndex = 0;
        }

private void CargarProductos()
        {
            var productos = ventaService.ObtenerProductos();

            CmbProductos.ItemsSource = productos;

            if (productos.Count > 0)
                CmbProductos.SelectedIndex = 0;
            else
                LblProducto.Text =
                    "No hay productos con existencias disponibles.";
        }

        private void CmbProductos_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (LblProducto == null)
                return;

            if (CmbProductos.SelectedItem is Producto producto)
            {
                LblProducto.Text =
                    $"Código: {producto.Codigo}  |  " +
                    $"Precio: {producto.Precio:C2}  |  " +
                    $"Existencias: {producto.Existencias}";
            }
            else
            {
                LblProducto.Text =
                    "Selecciona un producto.";
            }
        }

        private void BtnAgregar_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (CmbProductos.SelectedItem is not Producto producto)
            {
                MessageBox.Show(
                    "Selecciona un producto disponible.");
                return;
            }

            if (!int.TryParse(TxtCantidad.Text, out int cantidad)
                || cantidad <= 0)
            {
                MessageBox.Show(
                    "Escribe una cantidad válida mayor que cero.");
                return;
            }

            var existente = carrito.FirstOrDefault(
                d => d.ProductoId == producto.Id);

            long cantidadTotal =
                (long)cantidad + (existente?.Cantidad ?? 0);

            if (cantidadTotal > producto.Existencias)
            {
                MessageBox.Show(
                    $"Solo hay {producto.Existencias} unidades " +
                    $"disponibles de {producto.Nombre}.");
                return;
            }

            if (existente != null)
            {
                int posicion = carrito.IndexOf(existente);

                carrito[posicion] = new DetalleVenta
                {
                    ProductoId = producto.Id,
                    NombreProducto = producto.Nombre,
                    Cantidad = (int)cantidadTotal,
                    PrecioUnitario = producto.Precio,
                    Subtotal = producto.Precio * cantidadTotal
                };
            }
            else
            {
                carrito.Add(new DetalleVenta
                {
                    ProductoId = producto.Id,
                    NombreProducto = producto.Nombre,
                    Cantidad = cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = producto.Precio * cantidad
                });
            }

            TxtCantidad.Text = "1";
            ActualizarTotal();
        }

        private void BtnQuitar_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (TablaDetalle.SelectedItem is not DetalleVenta detalle)
            {
                MessageBox.Show(
                    "Selecciona un producto de la venta.");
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
            CmbClientes.SelectedIndex = 0;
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
            if (carrito.Count == 0)
            {
                MessageBox.Show(
                    "Agrega productos antes de registrar la venta.");
                return;
            }

            var seleccionado = CmbClientes.SelectedItem as Cliente;

            string cliente = seleccionado?.Nombre ?? "Público general";

            int? clienteId = seleccionado != null && seleccionado.Id > 0
                ? seleccionado.Id
                : null;

            if (cliente.Length > 150)
            {
                MessageBox.Show(
                    "El nombre del cliente no puede superar " +
                    "los 150 caracteres.");
                return;
            }

            decimal total = carrito.Sum(d => d.Subtotal);

            var confirmacion = MessageBox.Show(
                $"¿Confirmas registrar esta venta?\n\n" +
                $"Cliente: {(cliente == "" ? "Público general" : cliente)}\n" +
                $"Productos: {carrito.Count}\n" +
                $"Total: {total:C2}",
                "Confirmar venta",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmacion != MessageBoxResult.Yes)
                return;

            BtnRegistrar.IsEnabled = false;

            try
            {
                var detalles = carrito.Select(d => new DetalleVenta
                {
                    ProductoId = d.ProductoId,
                    Cantidad = d.Cantidad
                }).ToList();

                int ventaId = ventaService.RegistrarVenta(
                    usuarioActual.Id,
                    cliente,
                    detalles,
                    clienteId);

                MessageBox.Show(
                    $"Venta #{ventaId} registrada correctamente.\n" +
                    $"Total: {total:C2}\n\n" +
                    "Las existencias fueron actualizadas.",
                    "Venta registrada",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                carrito.Clear();
                CmbClientes.SelectedIndex = 0;
                TxtCantidad.Text = "1";

                CargarProductos();
                ActualizarTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo registrar la venta.\n" +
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


