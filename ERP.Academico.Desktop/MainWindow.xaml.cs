
using System.Windows;

namespace ERP.Academico.Desktop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnInicio_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Panel principal");
        }

        private void BtnInventario_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Módulo de inventario");
        }

        private void BtnCompras_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Módulo de compras");
        }

        private void BtnVentas_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Módulo de ventas");
        }

        private void BtnReportes_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Módulo de reportes");
        }
    }
}
