
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace ERP.Academico.Desktop
{
    public class Producto
    {
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Categoria { get; set; } = "";
        public decimal Precio { get; set; }
        public int Existencias { get; set; }
    }

    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<Producto> productos = new();
        private readonly ICollectionView vistaProductos;

        private Producto? productoSeleccionado;

        public MainWindow()
        {
            InitializeComponent();

            TablaProductos.ItemsSource = productos;

            vistaProductos = CollectionViewSource.GetDefaultView(
                TablaProductos.ItemsSource);

            vistaProductos.Filter = FiltrarProducto;

            ActualizarCantidad();
        }

        private void MostrarPagina(string titulo, string descripcion, bool inventario)
        {
            TituloPagina.Text = titulo;
            DescripcionPagina.Text = descripcion;

            PanelInicio.Visibility = inventario
                ? Visibility.Collapsed
                : Visibility.Visible;

            PanelInventario.Visibility = inventario
                ? Visibility.Visible
                : Visibility.Collapsed;

            MenuInicio.Background = inventario
                ? Brushes.Transparent
                : new SolidColorBrush(Color.FromRgb(41, 74, 117));

            MenuInventario.Background = inventario
                ? new SolidColorBrush(Color.FromRgb(41, 74, 117))
                : Brushes.Transparent;
        }

        private void BtnInicio_Click(object sender, RoutedEventArgs e)
        {
            MostrarPagina(
                "Panel principal",
                "Bienvenido al sistema ERP Académico",
                false);
        }

        private void BtnInventario_Click(object sender, RoutedEventArgs e)
        {
            MostrarPagina(
                "Inventario",
                "Administración de productos y existencias",
                true);
        }

        private void BtnCompras_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("El módulo de compras está en desarrollo.");
        }

        private void BtnVentas_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("El módulo de ventas está en desarrollo.");
        }

        private void BtnReportes_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("El módulo de reportes está en desarrollo.");
        }

        private bool LeerFormulario(out Producto producto)
        {
            producto = new Producto();

            string codigo = TxtCodigo.Text.Trim();
            string nombre = TxtNombre.Text.Trim();
            string categoria = TxtCategoria.Text.Trim();

            if (string.IsNullOrWhiteSpace(codigo) ||
                string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(categoria))
            {
                MessageBox.Show("Completa todos los campos del producto.");
                return false;
            }

            if (!decimal.TryParse(
                TxtPrecio.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal precio) || precio < 0)
            {
                MessageBox.Show("Escribe un precio válido.");
                return false;
            }

            if (!int.TryParse(TxtExistencias.Text, out int existencias)
                || existencias < 0)
            {
                MessageBox.Show("Escribe una cantidad válida de existencias.");
                return false;
            }

            producto = new Producto
            {
                Codigo = codigo,
                Nombre = nombre,
                Categoria = categoria,
                Precio = precio,
                Existencias = existencias
            };

            return true;
        }

        private void BtnAgregar_Click(object sender, RoutedEventArgs e)
        {
            if (!LeerFormulario(out Producto nuevo))
                return;

            bool existe = productos.Any(p =>
                p.Codigo.Equals(
                    nuevo.Codigo,
                    StringComparison.OrdinalIgnoreCase));

            if (existe)
            {
                MessageBox.Show("Ya existe un producto con ese código.");
                return;
            }

            productos.Add(nuevo);

            ActualizarCantidad();
            LimpiarFormulario();

            MessageBox.Show("Producto registrado correctamente.");
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            if (productoSeleccionado == null)
            {
                MessageBox.Show("Selecciona un producto de la tabla.");
                return;
            }

            if (!LeerFormulario(out Producto datos))
                return;

            bool codigoRepetido = productos.Any(p =>
                p != productoSeleccionado &&
                p.Codigo.Equals(
                    datos.Codigo,
                    StringComparison.OrdinalIgnoreCase));

            if (codigoRepetido)
            {
                MessageBox.Show("Ese código ya pertenece a otro producto.");
                return;
            }

            productoSeleccionado.Codigo = datos.Codigo;
            productoSeleccionado.Nombre = datos.Nombre;
            productoSeleccionado.Categoria = datos.Categoria;
            productoSeleccionado.Precio = datos.Precio;
            productoSeleccionado.Existencias = datos.Existencias;

            vistaProductos.Refresh();
            LimpiarFormulario();

            MessageBox.Show("Producto actualizado correctamente.");
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (productoSeleccionado == null)
            {
                MessageBox.Show("Selecciona el producto que deseas eliminar.");
                return;
            }

            MessageBoxResult respuesta = MessageBox.Show(
                "¿Deseas eliminar el producto seleccionado?",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (respuesta != MessageBoxResult.Yes)
                return;

            productos.Remove(productoSeleccionado);

            ActualizarCantidad();
            LimpiarFormulario();

            MessageBox.Show("Producto eliminado correctamente.");
        }

        private void TablaProductos_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            productoSeleccionado = TablaProductos.SelectedItem as Producto;

            if (productoSeleccionado == null)
                return;

            TxtCodigo.Text = productoSeleccionado.Codigo;
            TxtNombre.Text = productoSeleccionado.Nombre;
            TxtCategoria.Text = productoSeleccionado.Categoria;
            TxtPrecio.Text = productoSeleccionado.Precio.ToString(
                CultureInfo.CurrentCulture);
            TxtExistencias.Text = productoSeleccionado.Existencias.ToString();
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            TablaProductos.SelectedItem = null;
            productoSeleccionado = null;

            TxtCodigo.Clear();
            TxtNombre.Clear();
            TxtCategoria.Clear();
            TxtPrecio.Clear();
            TxtExistencias.Clear();

            TxtCodigo.Focus();
        }

        private bool FiltrarProducto(object objeto)
        {
            if (objeto is not Producto producto)
                return false;

            string busqueda = TxtBuscar.Text.Trim();

            if (string.IsNullOrWhiteSpace(busqueda))
                return true;

            return producto.Codigo.Contains(
                       busqueda, StringComparison.OrdinalIgnoreCase)
                   || producto.Nombre.Contains(
                       busqueda, StringComparison.OrdinalIgnoreCase)
                   || producto.Categoria.Contains(
                       busqueda, StringComparison.OrdinalIgnoreCase);
        }

        private void TxtBuscar_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            vistaProductos?.Refresh();
        }

        private void ActualizarCantidad()
        {
            int cantidad = productos.Count;

            TotalProductos.Text = cantidad.ToString();
            LblCantidad.Text = $"{cantidad} productos registrados";
        }
    }
}
