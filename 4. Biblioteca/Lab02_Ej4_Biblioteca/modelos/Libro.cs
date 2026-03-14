using System;

namespace Lab02_Ej4_Biblioteca.Models
{
    /// <summary>
    /// Representa un libro dentro del sistema de biblioteca.
    /// Guarda datos básicos y métricas necesarias para reportes (disponible y veces prestado).
    /// </summary>
    public class Libro
    {
        // Identificador único del libro (ejemplo: L001)
        public string Codigo { get; set; }

        // Datos descriptivos
        public string Titulo { get; set; }
        public string Autor { get; set; }

        // Estado del libro:
        // true  = está disponible para prestar
        // false = está prestado actualmente
        public bool Disponible { get; set; }

        // Contador histórico: cuántas veces se ha prestado este libro.
        // Se usa para ranking Top 5 y libro más/menos prestado.
        public int VecesPrestado { get; set; }

        public Libro() { }

        public Libro(string codigo, string titulo, string autor)
        {
            Codigo = codigo;
            Titulo = titulo;
            Autor = autor;

            // Por defecto, al crear un libro, está disponible y no tiene préstamos
            Disponible = true;
            VecesPrestado = 0;
        }

        /// <summary>
        /// Esto es útil para que el ComboBox muestre una forma legible.
        /// </summary>
        public override string ToString()
        {
            return $"{Codigo} - {Titulo}";
        }
    }
}