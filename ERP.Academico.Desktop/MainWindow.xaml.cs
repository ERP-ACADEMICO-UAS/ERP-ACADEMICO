
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using ERP.Academico.Desktop.Data;
using ERP.Academico.Desktop.Views;
using ERP.Academico.Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP.Academico.Desktop
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<Producto> productos = new();
        private readonly ICollectionView vistaProductos;

        private Producto? productoSeleccionado;
        private readonly Usuario usuarioActual;

        public MainWindow(Usuario usuario)
        {
            usuarioActual = usuario ??
                throw new ArgumentNullException(nameof(usuario));

            InitializeComponent();

            LblUsuarioConectado.Text = usuarioActual.Nombre;
            LblRolConectado.Text = usuarioActual.Rol;

            MenuUsuarios.Visibility =
                usuarioActual.Rol == "Administrador"
                    ? Visibility.Visible
                    : Visibility.Collapsed;

            TablaProductos.ItemsSource = productos;

            vistaProductos =
                CollectionViewSource.GetDefaultView(productos);

            vistaProductos.Filter = FiltrarProducto;

            try
            {
                using var db = new ErpDbContext();
                db.Database.Migrate();

                CargarProductos();
                ActualizarDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo iniciar la base de datos.\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }

            ActualizarCantidad();
        }

        private void CargarProductos()
        {
            using var db = new ErpDbContext();

            var lista = db.Productos
                .AsNoTracking()
                .OrderBy(p => p.Nombre)
                .ToList();

            productos.Clear();

            foreach (var producto in lista)
            {
                productos.Add(producto);
            }

            vistaProductos.Refresh();
            ActualizarCantidad();
        }

        private void ActualizarDashboard()
        {
            try
            {
                using var db = new ErpDbContext();

                TotalProductos.Text =
                    db.Productos.Count().ToString();

                TotalClientes.Text =
                    db.Clientes.Count().ToString();

                TotalProveedores.Text =
                    db.Proveedores.Count().ToString();

                var cultura = CultureInfo.GetCultureInfo("es-MX");

                decimal totalVentas = db.Ventas
                    .AsNoTracking()
                    .Select(v => v.Total)
                    .AsEnumerable()
                    .Sum();

                decimal totalCompras = db.Compras
                    .AsNoTracking()
                    .Select(c => c.Total)
                    .AsEnumerable()
                    .Sum();

                TotalVentas.Text =
                    totalVentas.ToString("C2", cultura);

                TotalCompras.Text =
                    totalCompras.ToString("C2", cultura);

                var ventas = db.Ventas
                    .AsNoTracking()
                    .OrderByDescending(v => v.Fecha)
                    .ThenByDescending(v => v.Id)
                    .Take(15)
                    .ToList()
                    .Select(v => new
                    {
                        Id = v.Id,
                        Fecha = v.Fecha,
                        Tipo = "Venta",
                        NombreCliente = v.NombreCliente,
                        Total = v.Total
                    });

                var compras = db.Compras
                    .AsNoTracking()
                    .Include(c => c.Proveedor)
                    .OrderByDescending(c => c.Fecha)
                    .ThenByDescending(c => c.Id)
                    .Take(15)
                    .ToList()
                    .Select(c => new
                    {
                        Id = c.Id,
                        Fecha = c.Fecha,
                        Tipo = "Compra",
                        NombreCliente =
                            c.Proveedor?.Nombre ?? "Sin proveedor",
                        Total = c.Total
                    });

                var actividad = ventas.Concat(compras)
                    .OrderByDescending(a => a.Fecha)
                    .ThenByDescending(a => a.Id)
                    .Take(15)
                    .ToList();

                TablaActividad.ItemsSource = actividad;

                TablaActividad.Visibility = actividad.Count > 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;

                LblSinActividad.Text =
                    "Todavía no se han registrado operaciones.";

                LblSinActividad.Visibility = actividad.Count == 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo actualizar el panel principal.\n" +
                    ex.Message);
            }
        }

private void MostrarPagina(
            string titulo,
            string descripcion,
            bool inventario)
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
                : new SolidColorBrush(
                    Color.FromRgb(41, 74, 117));

            MenuInventario.Background = inventario
                ? new SolidColorBrush(
                    Color.FromRgb(41, 74, 117))
                : Brushes.Transparent;
        }

        private void BtnInicio_Click(
            object sender,
            RoutedEventArgs e)
        {
            MostrarPagina(
                "Panel principal",
                "Bienvenido al sistema ERP Académico",
                false);

            ActualizarDashboard();
        }

        private void BtnInventario_Click(
            object sender,
            RoutedEventArgs e)
        {
            CargarProductos();

            MostrarPagina(
                "Inventario",
                "Administración de productos y existencias",
                true);
        }

        private void BtnCompras_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                var ventana = new ComprasWindow()
                {
                    Owner = this,
                    WindowStartupLocation =
                        WindowStartupLocation.CenterOwner
                };

                ventana.ShowDialog();

                CargarProductos();
                ActualizarDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo abrir el módulo de compras.\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnVentas_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                var ventana = new VentasWindow(usuarioActual)
                {
                    Owner = this
                };

                ventana.ShowDialog();

                CargarProductos();
                ActualizarDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo abrir el módulo de ventas.\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnClientes_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                var ventana = new ClientesWindow()
                {
                    Owner = this,
                    WindowStartupLocation =
                        WindowStartupLocation.CenterOwner
                };

                ventana.ShowDialog();

                ActualizarDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo abrir el módulo de clientes.\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

            private void BtnProveedores_Click(
                object sender,
                RoutedEventArgs e)
            {
                try
                {
                    var ventana = new ProveedoresWindow()
                    {
                        Owner = this,
                        WindowStartupLocation =
                            WindowStartupLocation.CenterOwner
                    };

                    ventana.ShowDialog();
                    ActualizarDashboard();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "No se pudo abrir el módulo de proveedores.\n" +
                        ex.Message,
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }

private void BtnReportes_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                var ventana = new ReportesWindow()
                {
                    Owner = this
                };

                ventana.ShowDialog();
                ActualizarDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo abrir el módulo de reportes.\n" +
                    ex.Message);
            }
        }

        private void BtnUsuarios_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                using var db = new ErpDbContext();

                var usuarioVigente = db.Usuarios
                    .AsNoTracking()
                    .FirstOrDefault(u =>
                        u.Id == usuarioActual.Id);

                if (usuarioVigente == null ||
                    !usuarioVigente.Activo ||
                    usuarioVigente.Rol != "Administrador")
                {
                    MessageBox.Show(
                        "No tienes permisos para administrar usuarios.");
                    return;
                }

                var ventana = new UsuariosWindow(usuarioVigente)
                {
                    Owner = this
                };

                ventana.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo abrir la administración de usuarios.\n" +
                    ex.Message);
            }
        }

        private void BtnCerrarSesion_Click(
            object sender,
            RoutedEventArgs e)
        {
            var login = new LoginWindow();

            Application.Current.ShutdownMode =
                ShutdownMode.OnExplicitShutdown;

            Application.Current.MainWindow = login;

            login.Show();

            Application.Current.ShutdownMode =
                ShutdownMode.OnMainWindowClose;

            Close();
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
                MessageBox.Show(
                    "Completa todos los campos.");
                return false;
            }

            if (codigo.Length > 30 ||
                nombre.Length > 150 ||
                categoria.Length > 80)
            {
                MessageBox.Show(
                    "Revisa la longitud del código, nombre o categoría.");
                return false;
            }

            if (!decimal.TryParse(
                TxtPrecio.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal precio) ||
                precio < 0 ||
                precio > 999999999.99m ||
                decimal.Round(precio, 2) != precio)
            {
                MessageBox.Show(
                    "Escribe un precio válido, con máximo dos decimales.");
                return false;
            }

            if (!int.TryParse(
                TxtExistencias.Text,
                out int existencias) ||
                existencias < 0)
            {
                MessageBox.Show(
                    "Escribe una cantidad válida.");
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

        private void BtnAgregar_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (!LeerFormulario(out Producto nuevo))
                return;

            try
            {
                using var db = new ErpDbContext();

                bool existe = db.Productos.Any(p =>
                    p.Codigo.ToUpper() ==
                    nuevo.Codigo.ToUpper());

                if (existe)
                {
                    MessageBox.Show(
                        "Ya existe un producto con ese código.");
                    return;
                }

                nuevo.Codigo =
                    nuevo.Codigo.ToUpperInvariant();

                db.Productos.Add(nuevo);
                db.SaveChanges();

                CargarProductos();
                LimpiarFormulario();
                ActualizarDashboard();

                MessageBox.Show(
                    "Producto registrado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo guardar el producto.\n" +
                    ex.Message);
            }
        }

        private void BtnEditar_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (productoSeleccionado == null)
            {
                MessageBox.Show(
                    "Selecciona un producto de la tabla.");
                return;
            }

            if (!LeerFormulario(out Producto datos))
                return;

            try
            {
                using var db = new ErpDbContext();

                var producto = db.Productos.Find(
                    productoSeleccionado.Id);

                if (producto == null)
                {
                    MessageBox.Show(
                        "El producto ya no existe.");

                    CargarProductos();
                    LimpiarFormulario();
                    return;
                }

                string codigo =
                    datos.Codigo.ToUpperInvariant();

                bool repetido = db.Productos.Any(p =>
                    p.Id != producto.Id &&
                    p.Codigo.ToUpper() == codigo);

                if (repetido)
                {
                    MessageBox.Show(
                        "Ese código ya pertenece a otro producto.");
                    return;
                }

                producto.Codigo = codigo;
                producto.Nombre = datos.Nombre;
                producto.Categoria = datos.Categoria;
                producto.Precio = datos.Precio;
                producto.Existencias = datos.Existencias;

                db.SaveChanges();

                CargarProductos();
                LimpiarFormulario();
                ActualizarDashboard();

                MessageBox.Show(
                    "Producto actualizado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo actualizar el producto.\n" +
                    ex.Message);
            }
        }

        private void BtnEliminar_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (productoSeleccionado == null)
            {
                MessageBox.Show(
                    "Selecciona un producto para eliminar.");
                return;
            }

            var respuesta = MessageBox.Show(
                "¿Deseas eliminar el producto seleccionado?",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (respuesta != MessageBoxResult.Yes)
                return;

            try
            {
                using var db = new ErpDbContext();

                var producto = db.Productos.Find(
                    productoSeleccionado.Id);

                if (producto == null)
                {
                    MessageBox.Show(
                        "El producto ya no existe.");

                    CargarProductos();
                    LimpiarFormulario();
                    return;
                }

                db.Productos.Remove(producto);
                db.SaveChanges();

                CargarProductos();
                LimpiarFormulario();
                ActualizarDashboard();

                MessageBox.Show(
                    "Producto eliminado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo eliminar el producto.\n" +
                    ex.Message);
            }
        }

        private void TablaProductos_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            productoSeleccionado =
                TablaProductos.SelectedItem as Producto;

            if (productoSeleccionado == null)
                return;

            TxtCodigo.Text =
                productoSeleccionado.Codigo;

            TxtNombre.Text =
                productoSeleccionado.Nombre;

            TxtCategoria.Text =
                productoSeleccionado.Categoria;

            TxtPrecio.Text =
                productoSeleccionado.Precio.ToString(
                    CultureInfo.CurrentCulture);

            TxtExistencias.Text =
                productoSeleccionado.Existencias.ToString();
        }

        private void BtnLimpiar_Click(
            object sender,
            RoutedEventArgs e)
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
                       busqueda,
                       StringComparison.OrdinalIgnoreCase)
                   || producto.Nombre.Contains(
                       busqueda,
                       StringComparison.OrdinalIgnoreCase)
                   || producto.Categoria.Contains(
                       busqueda,
                       StringComparison.OrdinalIgnoreCase);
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

            LblCantidad.Text =
                $"{cantidad} productos registrados";
        }
    }
}


