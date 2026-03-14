using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio8
{
    public partial class MenúPrincipal : Form
    {
        // Listas para almacenar los datos de partidos, equipos y jugadores
        List<Partido> listaPartidos = new List<Partido>();
        List<Equipo> listaEquipos = new List<Equipo>();
        List<Jugador> listaJugadores = new List<Jugador>();
        // Constructor del formulario MenúPrincipal
        public MenúPrincipal() => InitializeComponent();
        private void MenúPrincipal_Load(object sender, EventArgs e)
        {

        }

        // Evento para agregar un nuevo jugador
        private void btnAgregarJugador_Click(object sender, EventArgs e)
        {
            // Verificar si hay equipos registrados antes de permitir agregar jugadores
            if (listaEquipos.Count == 0)
            {
                MessageBox.Show("Debe registrar al menos un equipo primero");
                return;
            }
            // Abrir el formulario AgregarJugador y pasar las listas de jugadores y equipos
            AgregarJugador f = new AgregarJugador(listaJugadores, listaEquipos);
            f.ShowDialog();
        }

        // Evento para salir del programa
        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close(); // Cierra el formulario actual, que es el MenúPrincipal
        }


        // Evento para agregar un nuevo equipo
        private void btnAgregarEquipo_Click(object sender, EventArgs e)
        {
            FormEquipos E = new FormEquipos(listaEquipos);
            E.ShowDialog();
        }

        // Evento para agregar un nuevo partido
        private void btnAgregarPartido_Click(object sender, EventArgs e)
        {
            FormPartido P = new FormPartido(listaEquipos, listaPartidos, listaJugadores);
            P.ShowDialog();
        }

        // Evento para mostrar las estadísticas
        private void btnEstadisticas_Click(object sender, EventArgs e)
        {

            // Verificar si hay datos suficientes para mostrar estadísticas
            FormEstadisticas q = new FormEstadisticas(listaEquipos, listaPartidos, listaJugadores);
            q.ShowDialog();// Aquí se muestra el formulario de estadísticas
        }
    }
}
