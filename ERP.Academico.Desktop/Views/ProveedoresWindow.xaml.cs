using System.Windows;
using System.Windows.Controls;
using ERP.Academico.Desktop.Models;
using ERP.Academico.Desktop.Services;

namespace ERP.Academico.Desktop.Views
{
    public partial class ProveedoresWindow : Window
    {
        private readonly ProveedorService _servicio = new ProveedorService();
        private Proveedor? _seleccionado;

        public ProveedoresWindow()
        {
            InitializeComponent();
            Cargar();
        }

        private void Cargar() => dgProveedores.ItemsSource = _servicio.Listar(txtBuscar.Text);

        private Proveedor LeerFormulario(int id = 0) => new Proveedor
        {
            Id = id,
            Nombre = txtNombre.Text,
            Telefono = txtTelefono.Text,
            Correo = txtCorreo.Text,
            Direccion = txtDireccion.Text
        };

        private void Agregar_Click(object sender, RoutedEventArgs e)
        {
            var error = _servicio.Agregar(LeerFormulario());
            if (error != null) { lblMensaje.Text = error; return; }
            Limpiar();
            Cargar();
        }

        private void Modificar_Click(object sender, RoutedEventArgs e)
        {
            if (_seleccionado == null) { lblMensaje.Text = "Selecciona un proveedor de la tabla."; return; }
            var error = _servicio.Modificar(LeerFormulario(_seleccionado.Id));
            if (error != null) { lblMensaje.Text = error; return; }
            Limpiar();
            Cargar();
        }

        private void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            if (_seleccionado == null) { lblMensaje.Text = "Selecciona un proveedor de la tabla."; return; }
            var r = MessageBox.Show($"¿Eliminar a {_seleccionado.Nombre}?", "Confirmar",
                                    MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;

            var error = _servicio.Eliminar(_seleccionado.Id);
            if (error != null) { lblMensaje.Text = error; return; }
            Limpiar();
            Cargar();
        }

        private void Limpiar_Click(object sender, RoutedEventArgs e) => Limpiar();

        private void Limpiar()
        {
            _seleccionado = null;
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            lblMensaje.Text = "";
            dgProveedores.SelectedItem = null;
        }

        private void Buscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded) Cargar();
        }

        private void Proveedores_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgProveedores.SelectedItem is Proveedor p)
            {
                _seleccionado = p;
                txtNombre.Text = p.Nombre;
                txtTelefono.Text = p.Telefono;
                txtCorreo.Text = p.Correo;
                txtDireccion.Text = p.Direccion;
                lblMensaje.Text = "";
            }
        }
    }
}