using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7.Clima
{
  
    public class RegistroClima
    {
        // Guarda la fecha del registro
        public DateTime Fecha { get; set; }

        // Guarda la temperatura máxima del día
        public double TempMax { get; set; }

        // Guarda la temperatura mínima del día
        public double TempMin { get; set; }

        // Constructor de la clase
        // Sirve para crear un nuevo objeto RegistroClima
        // recibiendo la fecha, la temperatura máxima y la mínima
        public RegistroClima(DateTime fecha, double max, double min)
        {
            // Asigna la fecha recibida a la propiedad Fecha
            Fecha = fecha;

            // Asigna la temperatura máxima recibida a la propiedad TempMax
            TempMax = max;

            // Asigna la temperatura mínima recibida a la propiedad TempMin
            TempMin = min;
        }
    }
}