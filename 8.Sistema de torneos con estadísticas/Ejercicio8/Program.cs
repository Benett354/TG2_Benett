using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio8
{
   public static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);// Configura la aplicación para usar estilos visuales y texto compatible
            Application.Run(new MenúPrincipal());// Inicia la aplicación con el formulario MenúPrincipal
        }
    }
}
