using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Microsoft.Win32;
using ERP.Academico.Desktop.Models;
using ERP.Academico.Desktop.Services;

namespace ERP.Academico.Desktop.Views
{
    public partial class ComprobanteWindow : Window
    {
        private readonly Venta venta;

        public ComprobanteWindow(Venta venta)
        {
            InitializeComponent();

            this.venta = venta;

            TxtComprobante.Text =
                ComprobanteService.Generar(venta);
        }

        private void BtnGuardar_Click(
            object sender,
            RoutedEventArgs e)
        {
            var dialogo = new SaveFileDialog
            {
                FileName = $"Venta_{venta.Id:D6}.txt",
                Filter = "Archivo de texto (*.txt)|*.txt"
            };

            if (dialogo.ShowDialog() == true)
            {
                try
                {
                    File.WriteAllText(
                        dialogo.FileName,
                        TxtComprobante.Text);

                    MessageBox.Show(
                        "Comprobante guardado correctamente.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void BtnImprimir_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                var dialogo = new PrintDialog();

                if (dialogo.ShowDialog() == true)
                {
                    var documento = new FlowDocument(
                        new Paragraph(
                            new Run(TxtComprobante.Text)))
                    {
                        FontFamily = new FontFamily("Consolas"),
                        FontSize = 12,
                        PagePadding = new Thickness(20),
                        PageWidth = dialogo.PrintableAreaWidth,
                        PageHeight = dialogo.PrintableAreaHeight,
                        ColumnWidth = double.PositiveInfinity
                    };

                    dialogo.PrintDocument(
                        ((IDocumentPaginatorSource)documento)
                        .DocumentPaginator,
                        $"Comprobante de venta {venta.Id}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo imprimir: " + ex.Message);
            }
        }

        private void BtnCerrar_Click(
            object sender,
            RoutedEventArgs e)
        {
            Close();
        }
    }
}
