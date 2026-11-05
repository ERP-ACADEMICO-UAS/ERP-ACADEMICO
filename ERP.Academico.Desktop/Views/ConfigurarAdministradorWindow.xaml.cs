
using System;
using System.Windows;
using ERP.Academico.Desktop.Data;

namespace ERP.Academico.Desktop.Views
{
    public partial class ConfigurarAdministradorWindow : Window
    {
        public ConfigurarAdministradorWindow()
        {
            InitializeComponent();
        }

        private void BtnCrear_Click(
            object sender,
            RoutedEventArgs e)
        {
            string clave = TxtClave.Password;
            string confirmar = TxtConfirmar.Password;

            LblError.Text = "";

            if (string.IsNullOrEmpty(clave))
            {
                LblError.Text = "Ingresa una contraseña.";
                return;
            }

            if (clave != confirmar)
            {
                LblError.Text = "Las contraseñas no coinciden.";
                return;
            }

            try
            {
                DatabaseInitializer.CrearAdministradorInicial(clave);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                LblError.Text = "No se pudo crear el administrador.";

                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
