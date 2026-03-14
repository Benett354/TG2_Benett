using System;

namespace Ejercicio8
{ 
    public class Equipo
    {
        //guarda el nombre del  equipo
        public string Nombre { get; set; }
        //guarda los puntos del equipo
        public int Puntos { get; set; }
        // guarda los goles a favor del equipo
        public int GolesAFavor { get; set; }
        // guarda los goles en contra del equipo
        public int GolesEnContra { get; set; }
        // guarda la cantidad de partidos jugados por el equipo
        public int PartidosJugados { get; set; }
        // Calcula la diferencia de goles del equipo
        public int Diferencia
        {
            get { return GolesAFavor - GolesEnContra; }// Calcula la diferencia de goles
        }
        // Constructor para inicializar las propiedades del equipo
        public Equipo(string nombre)
        {
            // Asigna el nombre del equipo y inicializa las demás propiedades en 0
            Nombre = nombre;
            // Inicializa los puntos, goles a favor, goles en contra y partidos jugados en 0
            Puntos = 0;
            // Inicializa los goles a favor, goles en contra y partidos jugados en 0
            GolesAFavor = 0;
            // Inicializa los goles a favor, goles en contra y partidos jugados en 0
            GolesEnContra = 0;
            // Inicializa los goles a favor, goles en contra y partidos jugados en 0
            PartidosJugados = 0;
        }
        // Sobrescribe el método ToString para mostrar el nombre del equipo en los ComboBox
        public override string ToString()
        {
            return Nombre;
        }
    }
}