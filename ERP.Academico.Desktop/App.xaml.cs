
using System;
using System.Linq;
using System.Windows;
using ERP.Academico.Desktop.Data;
using ERP.Academico.Desktop.Views;

namespace ERP.Academico.Desktop
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                DatabaseInitializer.Inicializar();

                using (var db = new ErpDbContext())
                {
                    if (!db.Usuarios.Any())
                    {
                        var configuracion =
                            new ConfigurarAdministradorWindow();

                        bool? resultado = configuracion.ShowDialog();

                        if (resultado != true)
                        {
                            Shutdown();
                            return;
                        }
                    }
                }

                var login = new LoginWindow();

                MainWindow = login;

                ShutdownMode = ShutdownMode.OnMainWindowClose;

                login.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo iniciar el ERP.\n" + ex.Message,
                    "Error de inicio",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Shutdown();
            }
        }
    }
}
