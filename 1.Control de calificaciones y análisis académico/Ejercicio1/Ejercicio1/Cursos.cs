using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    public class Cursos
    {
        //propiedades de la clase
        public string Codigo { get; set; }
        public string Nombre { get; set; }

        //este es el constructor sin parametros
        public Cursos() { }
        
        //este es el constructor con parametros
        public Cursos(string codigo, string nombre)
        {
            //guardamos los parametros en las propiedades
            Codigo = codigo;
            Nombre = nombre;
        }

        //el tostring lo usaremos para convertir algun objeto a texto
        public override string ToString()
        {
            return Nombre;
        }
    }
}
