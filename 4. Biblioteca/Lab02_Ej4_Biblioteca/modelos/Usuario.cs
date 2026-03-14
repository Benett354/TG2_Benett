namespace Lab02_Ej4_Biblioteca.Models
{
    /// <summary>
    /// Representa un usuario que puede solicitar préstamos.
    /// </summary>
    public class Usuario
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }

        public Usuario() { }

        public Usuario(string codigo, string nombre)
        {
            Codigo = codigo;
            Nombre = nombre;
        }

        public override string ToString()
        {
            return $"{Codigo} - {Nombre}";
        }
    }
}