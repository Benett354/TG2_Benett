using System;
using System.Collections.Generic;

namespace Lab02_Ej5_Minimarket.Models
{
    /// Representa una venta registrada en el minimarket.
    /// Incluye información de cliente, fecha, número correlativo y el listado de productos vendidos.
    public class Venta
    {
        /// Número correlativo de venta (ej. 1, 2, 3...).
        /// Permite búsquedas por número y control de historial.
        public int Numero { get; set; }

        /// Fecha de la venta (normalmente solo fecha sin hora, según el diseño).
        /// Se utiliza para filtros día/mes o rango de fechas.
        public DateTime Fecha { get; set; }

        /// Código del cliente asociado a la venta.
        public string CodigoCliente { get; set; }

        /// Nombre del cliente para visualización directa en historial y reportes.
        public string NombreCliente { get; set; }

        /// Lista de líneas del detalle (productos vendidos).
        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();

        /// Total monetario de la venta (suma de subtotales del detalle).
        /// Se guarda para reportes: total vendido, ticket promedio, venta mayor/menor, etc.
        public decimal Total { get; set; }
    }
}