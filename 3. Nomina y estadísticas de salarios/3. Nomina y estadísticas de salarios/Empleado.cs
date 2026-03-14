using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _3.Nomina_y_estadísticas_de_salarios
{
    // Esta clase representa a un empleado dentro del sistema
    public class Empleado
    {
        
        public int Id;// Guarda el identificador único del empleado     
        public string Nombre;// Guarda el nombre del empleado
        public string Puesto;// Guarda el puesto o cargo del empleado

        // Guarda el tipo de pago del empleado
        // Puede ser "HORAS" o "FIJO"
        public string TipoPago;

        // Guarda la cantidad de horas trabajadas
        // Solo se usa cuando el empleado es pagado por horas
        public double Horas;

        // Guarda cuánto se paga por cada hora trabajada
        // Solo se usa cuando el empleado es pagado por horas
        public double Tarifa;

        // Guarda el salario fijo del empleado
        // Solo se usa cuando el tipo de pago es fijo
        public double SalarioFijo;

        // Este método calcula cuánto debe ganar el empleado
        public double CalcularPago()
        {
            // Verifica si el tipo de pago es por horas
            if (TipoPago == "HORAS")
            {
                // Multiplica las horas trabajadas por la tarifa
                double pago = Horas * Tarifa;

                // Devuelve el pago calculado
                return pago;
            }
            else
            {
                // Si no es por horas, entonces se asume que es salario fijo
                // Devuelve directamente el salario fijo
                return SalarioFijo;
            }
        }
    }
}