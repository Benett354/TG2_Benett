using System;

namespace Lab02_Ej4_Biblioteca.Models
{
    /// <summary>
    /// Representa un préstamo de un libro a un usuario.
    /// - Activo = true  => el libro no se ha devuelto
    /// - Activo = false => ya fue devuelto
    /// </summary>
    public class Prestamo
    {
        public int Id { get; set; }

        // Guardamos códigos para relacionar con Libro/Usuario
        public string CodigoLibro { get; set; }
        public string CodigoUsuario { get; set; }

        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }

        public bool Activo { get; set; }

        public Prestamo() { }
    }
}