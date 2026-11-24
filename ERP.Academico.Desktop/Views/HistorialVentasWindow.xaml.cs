using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ERP.Academico.Desktop.Models;
using ERP.Academico.Desktop.Services;

namespace ERP.Academico.Desktop.Views
{
    public partial class HistorialVentasWindow : Window
    {
        private readonly VentaService ventaService = new();

        public HistorialVentasWindow()
        {
            InitializeComponent();
            CargarVentas();
        }

        private void CargarVentas()
        {
            try
            {
                if (FechaDesde.SelectedDate.HasValue &&
                    FechaHasta.SelectedDate.HasValue &&
                    FechaDesde.SelectedDate.Value.Date >
                    FechaHasta.SelectedDate.Value.Date)
                {
                    MessageBox.Show(
                        "La fecha inicial no puede ser mayor que la final.");
                    return;
                }

                IEnumerable<Venta> ventas =
                    ventaService.ObtenerVentas();

                string busqueda = TxtBuscar.Text.Trim();

                if (!string.IsNullOrWhiteSpace(busqueda))
                {
                    ventas = ventas.Where(v =>
                        v.NombreCliente.Contains(
                            busqueda,
                            StringComparison.OrdinalIgnoreCase)
                        || v.Id.ToString() == busqueda);
                }

                if (FechaDesde.SelectedDate.HasValue)
                {
                    DateTime desde =
                        FechaDesde.SelectedDate.Value.Date;

                    ventas = ventas.Where(v =>
                        v.Fecha.Date >= desde);
                }

                if (FechaHasta.SelectedDate.HasValue)
                {
                    DateTime hasta =
                        FechaHasta.SelectedDate.Value.Date;

                    ventas = ventas.Where(v =>
                        v.Fecha.Date <= hasta);
                }

                var resultado = ventas
                    .OrderByDescending(v => v.Fecha)
                    .ToList();

                TablaVentas.ItemsSource = resultado;
                TablaDetalles.ItemsSource = null;

                LblDetalle.Text = "Detalle de la venta";

                LblCantidadVentas.Text =
                    $"Ventas encontradas: {resultado.Count}";

                LblTotalVentas.Text =
                    $"Total: {resultado.Sum(v => v.Total):C2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo cargar el historial.\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnBuscar_Click(
            object sender,
            RoutedEventArgs e)
        {
            CargarVentas();
        }

        private void BtnLimpiar_Click(
            object sender,
            RoutedEventArgs e)
        {
            TxtBuscar.Clear();
            FechaDesde.SelectedDate = null;
            FechaHasta.SelectedDate = null;

            CargarVentas();
        }

        private void TablaVentas_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (TablaVentas.SelectedItem is Venta venta)
            {
                TablaDetalles.ItemsSource = venta.Detalles;

                LblDetalle.Text =
                    $"Detalle de la venta #{venta.Id}";
            }
            else
            {
                TablaDetalles.ItemsSource = null;
                LblDetalle.Text = "Detalle de la venta";
            }
        }

                private void BtnComprobante_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (TablaVentas.SelectedItem is not Venta venta)
            {
                MessageBox.Show(
                    "Selecciona una venta del historial.");
                return;
            }

            var ventana = new ComprobanteWindow(venta)
            {
                Owner = this
            };

            ventana.ShowDialog();
        }
        private void BtnCerrar_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
    }
}

