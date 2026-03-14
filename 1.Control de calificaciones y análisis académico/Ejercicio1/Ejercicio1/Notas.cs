using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    public class Notas
    {
        //propiedades de las clases
        public int Id { get; set; }
        public string Alumno { get; set; }  
        public string Asignatura { get;set; }
        public double RNota { get; set; }
        
        //Constructor sin parametros
        public Notas () { }
        //Constructor con parametros
        public Notas (int id, string alumno, string asignatura, double nota)
        {
            //guardamos la informacion en cada campo cuando recibimos 
            //lo que escribe el usuario
            Id = id;
            Alumno = alumno;
            Asignatura = asignatura;
            RNota = nota;
        }
    }
}
