
using System;
using System.Windows;
using System.Windows.Controls;
using ERP.Academico.Desktop.Models;
using ERP.Academico.Desktop.Services;

namespace ERP.Academico.Desktop.Views
{
    public partial class UsuariosWindow : Window
    {
        private readonly UsuarioService servicio = new();
        private readonly Usuario administradorActual;

        public UsuariosWindow(Usuario administrador)
        {
            InitializeComponent();

            administradorActual = administrador;

            if (administrador.Rol != "Administrador" ||
                !administrador.Activo)
            {
                throw new UnauthorizedAccessException(
                    "No tienes permisos para administrar usuarios.");
            }

            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            TablaUsuarios.ItemsSource =
                servicio.ObtenerUsuarios();
        }

        private void BtnCrear_Click(
            object sender,
            RoutedEventArgs e)
        {
            LblMensaje.Text = "";

            try
            {
                string rol =
                    (CmbRol.SelectedItem as ComboBoxItem)?
                    .Content?.ToString() ?? "Usuario";

                servicio.CrearUsuario(
                    TxtNombre.Text,
                    TxtUsuario.Text,
                    TxtContrasena.Password,
                    rol);

                TxtNombre.Clear();
                TxtUsuario.Clear();
                TxtContrasena.Clear();
                CmbRol.SelectedIndex = 1;

                CargarUsuarios();

                MessageBox.Show(
                    "Usuario creado correctamente.",
                    "ERP Académico",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                LblMensaje.Text = ex.Message;
            }
        }

        private void BtnEstado_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (TablaUsuarios.SelectedItem is not Usuario usuario)
            {
                MessageBox.Show(
                    "Selecciona un usuario de la tabla.");
                return;
            }

            try
            {
                servicio.CambiarEstado(
                    usuario.Id,
                    administradorActual.Id);

                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Administración de usuarios",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
    }
}
