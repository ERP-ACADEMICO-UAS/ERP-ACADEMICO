
using System;
using System.Collections.Generic;

namespace ERP.Academico.Desktop.Models
{
    public class Venta
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public int UsuarioId { get; set; }

        public int? ClienteId { get; set; }

        public Cliente? Cliente { get; set; }

        public string NombreCliente { get; set; } =
            "Público general";

        public decimal Total { get; set; }

        public List<DetalleVenta> Detalles { get; set; } =
            new();
    }
}

