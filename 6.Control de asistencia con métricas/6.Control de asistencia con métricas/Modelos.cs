using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6.Control_de_asistencia_con_métricas
{

    public class Estudiante
    {
      
        public int Id;  // Guarda el ID interno del estudiante

        
        public string Carne;// Guarda el carné del estudiante

        
        public string Nombre;// Guarda el nombre del estudiante

        // Este método se ejecuta automáticamente cuando el objeto
        // se quiere mostrar en un ListBox, ComboBox o en texto
        public override string ToString()
        {
            // Devuelve el carné y el nombre en un solo texto
            return Carne + " - " + Nombre;
        }
    }

   
    public class Sesion // Esta clase representa una sesión o clase impartida
    {
        
        public int Id;// Guarda el ID interno de la sesión

        
        public DateTime Fecha;// Guarda la fecha en que se realizó la sesión

        
        public string Tema;// Guarda el tema visto en la sesión

        // Este método sirve para mostrar la sesión en controles
        // como ListBox o ComboBox de una forma más entendible
        public override string ToString()
        {
            
            return Fecha.ToString("yyyy-MM-dd") + " - " + Tema;// Muestra la fecha y el tema en un solo texto
        }
    }

    
    public class Asistencia// Esta clase guarda el registro de asistencia de un estudiante en una sesión
    {
        
        public int EstudianteId;// Guarda el ID del estudiante que pertenece a esta asistencia

        
        public int SesionId;// Guarda el ID de la sesión a la que pertenece esta asistencia

        // Indica si el estudiante asistió o no
        // true = sí asistió
        // false = no asistió
        public bool Presente;
    }

   
    public class ReporteFila // Esta clase se usa solo para mostrar datos en el DataGridView del reporte
    {
     
        public string Carne { get; set; }   // Guarda el carné del estudiante

    
        public string Nombre { get; set; }    // Guarda el nombre del estudiante

       
        public int Presentes { get; set; } // Guarda cuántas veces estuvo presente

        
        public int TotalSesiones { get; set; }// Guarda el total de sesiones registradas

       
        public double Porcentaje { get; set; } // Guarda el porcentaje de asistencia del estudiante
    }

    
    public class BusquedaFila// Esta clase se usa solo para mostrar resultados de búsquedas
    {
        
        public string Fecha { get; set; }// Guarda la fecha de la sesión

    
        public string Sesion { get; set; }    // Guarda el nombre o tema de la sesión

     
        public string Carne { get; set; }   // Guarda el carné del estudiante

        
        public string Nombre { get; set; }// Guarda el nombre del estudiante

        
        public string Presente { get; set; }// Guarda si estuvo presente, no estuvo o no hay registro
    }
}