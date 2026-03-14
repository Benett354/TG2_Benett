using System;

namespace Ejercicio8
{
    public class Jugador
    {
        //guarda el numero, nombre, equipo y goles de cada jugador
        public int Numero { get; set; }
        //guarda el nombre del jugador
        public string Nombre { get; set; }
        //guarda el equipo al que pertenece el jugador
        public string Equipo { get; set; }
        //guarda la cantidad de goles que ha anotado el jugador
        public int Goles { get; set; }

        // Constructor para inicializar las propiedades del jugador
        public Jugador(int numero, string nombre, string equipo)
        {
            Numero = numero;// Asigna el número del jugador
            Nombre = nombre;// Asigna el nombre del jugador
            Equipo = equipo;// Asigna el equipo al que pertenece el jugador
            Goles = 0;//  Inicializa los goles del jugador en 0
        }
    }
}