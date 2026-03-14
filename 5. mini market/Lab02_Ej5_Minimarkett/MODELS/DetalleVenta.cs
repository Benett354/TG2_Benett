namespace Lab02_Ej5_Minimarket.Models
{
    /// Representa una línea del detalle de una venta (producto, cantidad y precio).
    /// Se utiliza tanto en el "carrito" temporal como en el historial de ventas registradas.
    public class DetalleVenta
    {
        /// Código del producto vendido.
        public string CodigoProducto { get; set; }

        /// Nombre del producto vendido.
        /// Se guarda para mostrar el detalle de manera directa en reportes y grids.
        public string NombreProducto { get; set; }

        /// Cantidad de unidades vendidas.
        public int Cantidad { get; set; }

        /// Precio unitario aplicado en la venta.
        /// Se guarda para mantener consistencia aunque el precio del producto cambie en el futuro.
        public decimal PrecioUnitario { get; set; }

        /// Subtotal calculado automáticamente: Cantidad * PrecioUnitario.
        public decimal Subtotal => Cantidad * PrecioUnitario;

        /// Constructor vacío requerido para enlazado de datos (DataBinding).
        public DetalleVenta() { }

        /// Constructor para crear una línea de detalle con datos iniciales.
        public DetalleVenta(string cod, string nombre, int cantidad, decimal precio)
        {
            CodigoProducto = cod;
            NombreProducto = nombre;
            Cantidad = cantidad;
            PrecioUnitario = precio;
        }
    }
}