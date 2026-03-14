using System;

namespace Ejercicio8
{ 
    public class Partido
    {
        public Equipo Equipo1 { get; set; }// Equipo local
        public Equipo Equipo2 { get; set; }// Equipo visitante

        public int Goles1 { get; set; }// Goles del equipo local
        public int Goles2 { get; set; }// Goles del equipo visitante

        // Constructor
        public Partido(Equipo e1, Equipo e2, int g1, int g2)
        {
            Equipo1 = e1;// Asignar el equipo local
            // Asignar el equipo visitante
            Equipo2 = e2;
            // Asignar los goles del equipo local
            Goles1 = g1;
            // Asignar los goles del equipo visitante
            Goles2 = g2;
        }
    }
}