using System.Windows;
using System.Windows.Controls;
using ERP.Academico.Desktop.Models;
using ERP.Academico.Desktop.Services;

namespace ERP.Academico.Desktop.Views
{
    public partial class ClientesWindow : Window
    {
        private readonly ClienteService _servicio = new ClienteService();
        private Cliente? _seleccionado;

        public ClientesWindow()
        {
            InitializeComponent();
            Cargar();
        }

        private void Cargar() => dgClientes.ItemsSource = _servicio.Listar(txtBuscar.Text);

        private Cliente LeerFormulario(int id = 0) => new Cliente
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
            if (_seleccionado == null) { lblMensaje.Text = "Selecciona un cliente de la tabla."; return; }
            var error = _servicio.Modificar(LeerFormulario(_seleccionado.Id));
            if (error != null) { lblMensaje.Text = error; return; }
            Limpiar();
            Cargar();
        }

        private void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            if (_seleccionado == null) { lblMensaje.Text = "Selecciona un cliente de la tabla."; return; }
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
            dgClientes.SelectedItem = null;
        }

        private void Buscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded) Cargar();
        }

        private void Clientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgClientes.SelectedItem is Cliente c)
            {
                _seleccionado = c;
                txtNombre.Text = c.Nombre;
                txtTelefono.Text = c.Telefono;
                txtCorreo.Text = c.Correo;
                txtDireccion.Text = c.Direccion;
                lblMensaje.Text = "";
            }
        }
    }
}
