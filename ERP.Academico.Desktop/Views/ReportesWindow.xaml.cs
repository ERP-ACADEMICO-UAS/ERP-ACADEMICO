using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using Microsoft.EntityFrameworkCore;
using ERP.Academico.Desktop.Data;

namespace ERP.Academico.Desktop.Views
{
    public partial class ReportesWindow : Window
    {
        private DataTable datos = new();
        private string nombreReporte = "Ventas";

        private readonly CultureInfo cultura =
            CultureInfo.GetCultureInfo("es-MX");

        public ReportesWindow()
        {
            InitializeComponent();

            FechaInicio.SelectedDate =
                new DateTime(DateTime.Today.Year,
                             DateTime.Today.Month, 1);

            FechaFin.SelectedDate = DateTime.Today;

            Consultar();
        }

        private void BtnConsultar_Click(
            object sender, RoutedEventArgs e)
        {
            Consultar();
        }

        private void Consultar()
        {
            try
            {
                int tipo = CmbReporte.SelectedIndex;

                DateTime inicio =
                    FechaInicio.SelectedDate?.Date
                    ?? DateTime.Today;

                DateTime fin =
                    FechaFin.SelectedDate?.Date
                    ?? DateTime.Today;

                if (tipo != 2 && tipo != 3 && inicio > fin)
                {
                    MessageBox.Show(
                        "La fecha inicial no puede ser mayor a la final.");
                    return;
                }

                DateTime limite = fin.AddDays(1);

                using var db = new ErpDbContext();

                var tabla = new DataTable();

                decimal importe = 0;
                long unidades = 0;

                TituloImporte.Text = "Importe total";

                if (tipo == 0)
                {
                    nombreReporte = "Ventas";

                    tabla.Columns.Add("Folio", typeof(int));
                    tabla.Columns.Add("Fecha");
                    tabla.Columns.Add("Cliente");
                    tabla.Columns.Add("Unidades", typeof(long));
                    tabla.Columns.Add("Total MXN", typeof(decimal));

                    var ventas = db.Ventas
                        .AsNoTracking()
                        .Include(v => v.Detalles)
                        .Where(v => v.Fecha >= inicio &&
                                    v.Fecha < limite)
                        .OrderByDescending(v => v.Fecha)
                        .ToList();

                    foreach (var venta in ventas)
                    {
                        long cantidad = venta.Detalles
                            .Sum(d => (long)d.Cantidad);

                        tabla.Rows.Add(
                            venta.Id,
                            venta.Fecha.ToString("dd/MM/yyyy HH:mm"),
                            venta.NombreCliente,
                            cantidad,
                            venta.Total);

                        importe += venta.Total;
                        unidades += cantidad;
                    }
                }
                else if (tipo == 1)
                {
                    nombreReporte = "Compras";

                    tabla.Columns.Add("Folio", typeof(int));
                    tabla.Columns.Add("Fecha");
                    tabla.Columns.Add("Proveedor");
                    tabla.Columns.Add("Unidades", typeof(long));
                    tabla.Columns.Add("Total MXN", typeof(decimal));

                    var compras = db.Compras
                        .AsNoTracking()
                        .Include(c => c.Proveedor)
                        .Include(c => c.Detalles)
                        .Where(c => c.Fecha >= inicio &&
                                    c.Fecha < limite)
                        .OrderByDescending(c => c.Fecha)
                        .ToList();

                    foreach (var compra in compras)
                    {
                        long cantidad = compra.Detalles
                            .Sum(d => (long)d.Cantidad);

                        tabla.Rows.Add(
                            compra.Id,
                            compra.Fecha.ToString("dd/MM/yyyy HH:mm"),
                            compra.Proveedor?.Nombre ?? "Sin proveedor",
                            cantidad,
                            compra.Total);

                        importe += compra.Total;
                        unidades += cantidad;
                    }
                }
                else if (tipo == 2 || tipo == 3)
                {
                    nombreReporte = tipo == 2
                        ? "Inventario"
                        : "Existencias bajas";

                    TituloImporte.Text =
                        "Valor a precio de venta";

                    tabla.Columns.Add("Codigo");
                    tabla.Columns.Add("Producto");
                    tabla.Columns.Add("Categoria");
                    tabla.Columns.Add("Precio MXN", typeof(decimal));
                    tabla.Columns.Add("Existencias", typeof(int));
                    tabla.Columns.Add("Valor MXN", typeof(decimal));

                    var consulta = db.Productos.AsNoTracking();

                    if (tipo == 3)
                        consulta = consulta.Where(
                            p => p.Existencias <= 5);

                    var productos = consulta
                        .OrderBy(p => p.Existencias)
                        .ThenBy(p => p.Nombre)
                        .ToList();

                    foreach (var producto in productos)
                    {
                        decimal valor =
                            producto.Precio * producto.Existencias;

                        tabla.Rows.Add(
                            producto.Codigo,
                            producto.Nombre,
                            producto.Categoria,
                            producto.Precio,
                            producto.Existencias,
                            valor);

                        importe += valor;
                        unidades += producto.Existencias;
                    }
                }
                else if (tipo == 4)
                {
                    nombreReporte = "Detalle de ventas";

                    tabla.Columns.Add("Folio", typeof(int));
                    tabla.Columns.Add("Fecha");
                    tabla.Columns.Add("Cliente");
                    tabla.Columns.Add("Producto");
                    tabla.Columns.Add("Cantidad", typeof(int));
                    tabla.Columns.Add("Precio MXN", typeof(decimal));
                    tabla.Columns.Add("Subtotal MXN", typeof(decimal));

                    var ventas = db.Ventas
                        .AsNoTracking()
                        .Include(v => v.Detalles)
                        .Where(v => v.Fecha >= inicio &&
                                    v.Fecha < limite)
                        .OrderByDescending(v => v.Fecha)
                        .ToList();

                    foreach (var venta in ventas)
                    {
                        foreach (var detalle in venta.Detalles)
                        {
                            tabla.Rows.Add(
                                venta.Id,
                                venta.Fecha.ToString("dd/MM/yyyy HH:mm"),
                                venta.NombreCliente,
                                detalle.NombreProducto,
                                detalle.Cantidad,
                                detalle.PrecioUnitario,
                                detalle.Subtotal);

                            importe += detalle.Subtotal;
                            unidades += detalle.Cantidad;
                        }
                    }
                }
                else if (tipo == 5)
                {
                    nombreReporte = "Detalle de compras";

                    tabla.Columns.Add("Folio", typeof(int));
                    tabla.Columns.Add("Fecha");
                    tabla.Columns.Add("Proveedor");
                    tabla.Columns.Add("Producto");
                    tabla.Columns.Add("Cantidad", typeof(int));
                    tabla.Columns.Add("Costo MXN", typeof(decimal));
                    tabla.Columns.Add("Subtotal MXN", typeof(decimal));

                    var compras = db.Compras
                        .AsNoTracking()
                        .Include(c => c.Proveedor)
                        .Include(c => c.Detalles)
                        .Where(c => c.Fecha >= inicio &&
                                    c.Fecha < limite)
                        .OrderByDescending(c => c.Fecha)
                        .ToList();

                    foreach (var compra in compras)
                    {
                        foreach (var detalle in compra.Detalles)
                        {
                            tabla.Rows.Add(
                                compra.Id,
                                compra.Fecha.ToString("dd/MM/yyyy HH:mm"),
                                compra.Proveedor?.Nombre ?? "Sin proveedor",
                                detalle.NombreProducto,
                                detalle.Cantidad,
                                detalle.PrecioUnitario,
                                detalle.Subtotal);

                            importe += detalle.Subtotal;
                            unidades += detalle.Cantidad;
                        }
                    }
                }

                datos = tabla;

                TablaReporte.ItemsSource = datos.DefaultView;

                LblRegistros.Text = datos.Rows.Count.ToString("N0");
                LblImporte.Text = importe.ToString("C2", cultura);
                LblUnidades.Text = unidades.ToString("N0");

                LblEstado.Text = tipo == 2
                    ? "Inventario actual. No aplica filtro por fechas."
                    : tipo == 3
                    ? "Productos con cinco unidades o menos."
                    : $"Periodo: {inicio:dd/MM/yyyy} al {fin:dd/MM/yyyy}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo generar el reporte.\n" + ex.Message);
            }
        }

        private static string EscaparCsv(object valor)
        {
            string texto = Convert.ToString(
                valor, CultureInfo.InvariantCulture) ?? "";

            if (valor is string &&
                texto.TrimStart().Length > 0 &&
                "=+-@".Contains(texto.TrimStart()[0]))
            {
                texto = "'" + texto;
            }

            return "\"" + texto.Replace("\"", "\"\"") + "\"";
        }

        private void BtnExportar_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                if (datos.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No existen registros para exportar.");
                    return;
                }

                var dialogo = new SaveFileDialog
                {
                    Filter = "Archivo CSV (*.csv)|*.csv",
                    FileName = nombreReporte.Replace(" ", "_")
                        + "_" + DateTime.Now.ToString("yyyyMMdd")
                        + ".csv"
                };

                if (dialogo.ShowDialog() != true)
                    return;

                var csv = new StringBuilder();

                csv.AppendLine(string.Join(",",
                    datos.Columns.Cast<DataColumn>()
                        .Select(c => EscaparCsv(c.ColumnName))));

                foreach (DataRow fila in datos.Rows)
                {
                    csv.AppendLine(string.Join(",",
                        fila.ItemArray.Select(EscaparCsv)));
                }

                File.WriteAllText(
                    dialogo.FileName,
                    csv.ToString(),
                    new UTF8Encoding(true));

                MessageBox.Show(
                    "Reporte exportado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo exportar el reporte.\n" + ex.Message);
            }
        }

        private void BtnCerrar_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
