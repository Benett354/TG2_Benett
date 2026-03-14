namespace Lab02_Ej5_Minimarket.Models
{
    /// Representa un producto disponible para venta.
    /// Contiene el precio de venta y el stock para validación de existencias durante la facturación.
    public class Producto
    {
        /// Identificador único del producto (ej. P001).
        public string Codigo { get; set; }

        /// Nombre del producto (ej. "Soda 600ml").
        public string Nombre { get; set; }

        /// Precio unitario del producto (moneda local).
        /// Se usa para calcular subtotales y total de la venta.
        public decimal Precio { get; set; }

        /// Existencias actuales del producto.
        /// Se descuenta al finalizar una venta para mantener coherencia del inventario.
        public int Stock { get; set; }

        /// Constructor vacío requerido para enlazado de datos (DataBinding).
        public Producto() { }

        /// Constructor para crear un producto con información inicial.
        public Producto(string codigo, string nombre, decimal precio, int stock)
        {
            Codigo = codigo;
            Nombre = nombre;
            Precio = precio;
            Stock = stock;
        }
        /// Representación amigable para controles visuales como ComboBox.
        public override string ToString() => $"{Codigo} - {Nombre} (Q{Precio})";
    }
}