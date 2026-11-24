using System;
using System.Text;
using ERP.Academico.Desktop.Models;

namespace ERP.Academico.Desktop.Services
{
    public static class ComprobanteService
    {
        public static string Generar(Venta venta)
        {
            var texto = new StringBuilder();

            texto.AppendLine("========================================");
            texto.AppendLine("          ERP ACADEMICO UAS");
            texto.AppendLine("          COMPROBANTE DE VENTA");
            texto.AppendLine("========================================");
            texto.AppendLine($"Folio: {venta.Id:D6}");
            texto.AppendLine($"Fecha: {venta.Fecha:dd/MM/yyyy HH:mm}");
            texto.AppendLine($"Cliente: {venta.NombreCliente}");
            texto.AppendLine($"Vendedor ID: {venta.UsuarioId}");
            texto.AppendLine("----------------------------------------");

            foreach (var detalle in venta.Detalles)
            {
                texto.AppendLine(detalle.NombreProducto);
                texto.AppendLine(
                    $"{detalle.Cantidad} x " +
                    $"{detalle.PrecioUnitario:C2} = " +
                    $"{detalle.Subtotal:C2}");
            }

            texto.AppendLine("----------------------------------------");
            texto.AppendLine($"TOTAL: {venta.Total:C2}");
            texto.AppendLine("========================================");
            texto.AppendLine("Gracias por su compra.");
            texto.AppendLine("Comprobante interno sin validez fiscal.");

            return texto.ToString();
        }
    }
}
