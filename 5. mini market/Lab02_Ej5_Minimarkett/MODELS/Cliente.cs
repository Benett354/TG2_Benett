namespace Lab02_Ej5_Minimarket.Models
{

    /// Representa un cliente del minimarket.
    /// Se utiliza para asociar una venta con la persona que realiza la compra y para reportes por cliente.

    public class Cliente
    {

        /// Identificador único del cliente (ej. C001)
        public string Codigo { get; set; }

        /// Nombre del cliente (ej. "Ana Gómez").
        public string Nombre { get; set; }

 
        /// Constructor vacío requerido para enlazado de datos (DataBinding) y serialización básica.
        public Cliente() { }
     
        /// Constructor para crear instancias de cliente con datos iniciales.
        public Cliente(string codigo, string nombre)
        {
            Codigo = codigo;
            Nombre = nombre;
        }

        /// Representación amigable para controles como ComboBox.
        public override string ToString() => $"{Codigo} - {Nombre}";
    }
}