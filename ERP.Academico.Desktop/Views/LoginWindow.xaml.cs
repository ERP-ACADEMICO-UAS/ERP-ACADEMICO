
using System;
using System.Windows;
using ERP.Academico.Desktop.Models;
using ERP.Academico.Desktop.Services;

namespace ERP.Academico.Desktop.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService authService = new();

        public LoginWindow()
        {
            InitializeComponent();
            TxtUsuario.Focus();
        }

        private void BtnIngresar_Click(
            object sender,
            RoutedEventArgs e)
        {
            LblMensaje.Text = "";

            string nombreUsuario = TxtUsuario.Text.Trim();
            string contrasena = TxtContrasena.Password;

            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrEmpty(contrasena))
            {
                LblMensaje.Text =
                    "Ingresa tu usuario y contraseña.";
                return;
            }

            try
            {
                Usuario? usuario = authService.IniciarSesion(
                    nombreUsuario,
                    contrasena);

                if (usuario == null)
                {
                    LblMensaje.Text =
                        "Usuario o contraseña incorrectos.";

                    TxtContrasena.Clear();
                    return;
                }

                var dashboard = new MainWindow();

                Application.Current.ShutdownMode =
                    ShutdownMode.OnExplicitShutdown;

                Application.Current.MainWindow = dashboard;

                dashboard.Show();

                Application.Current.ShutdownMode =
                    ShutdownMode.OnMainWindowClose;

                Close();
            }
            catch (Exception ex)
            {
                LblMensaje.Text =
                    "No se pudo iniciar sesión.";

                MessageBox.Show(
                    ex.Message,
                    "Error de autenticación",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
