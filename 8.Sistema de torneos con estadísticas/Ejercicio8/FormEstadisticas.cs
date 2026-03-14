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
    public partial class FormEstadisticas : Form
    {
        //listas para guardar los datos de jugadores, equipos y partidos
        List<Jugador> listaJugadores;
        List<Equipo> listaEquipos;
        List<Partido> listaPartidos;

        // Constructor del formulario FormEstadisticas, recibe las listas de equipos, partidos y jugadores
        public FormEstadisticas(List<Equipo> equipos, List<Partido> partidos, List<Jugador> jugadores)
        {
            InitializeComponent();
            listaEquipos = equipos;
            listaPartidos = partidos;
            listaJugadores = jugadores;
        }

        private void FormEstadisticas_Load(object sender, EventArgs e)
        {

        }

        // Método para mostrar el máximo goleador de la liga
        private void MostrarMaximoGoleador()
        {
            if (listaJugadores.Count == 0)
            {
                MessageBox.Show("No hay jugadores registrados");
                return;
            }
            // Ordena la lista de jugadores por goles en orden descendente y obtiene el primero (máximo goleador)
            Jugador goleador = listaJugadores
                .OrderByDescending(j => j.Goles)
                .First();

            MessageBox.Show("Máximo goleador: " + goleador.Nombre +
                            "\nEquipo: " + goleador.Equipo +
                            "\nGoles: " + goleador.Goles);
        }

        // Evento del botón para mostrar el máximo goleador
        private void btngoleador_Click(object sender, EventArgs e)
        {
            MostrarMaximoGoleador();
        }

        // Método para mostrar el equipo con mejor rendimiento (más puntos)
        private void MostrarMejorEquipo()
        {
            if (listaEquipos.Count == 0)
            {
                MessageBox.Show("No hay equipos registrados");
                return;
            }

            Equipo mejor = listaEquipos
                .OrderByDescending(e => e.Puntos)
                .First();

            MessageBox.Show("Equipo con mejor rendimiento:\n" +
                            mejor.Nombre +
                            "\nPuntos: " + mejor.Puntos);
        }

        // Evento del botón para mostrar el equipo con mejor rendimiento
        private void btnequipobest_Click(object sender, EventArgs e)
        {
            MostrarMejorEquipo();
        }


        // Evento del botón para buscar jugadores por nombre
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // Validar que el campo de búsqueda no esté vacío
            string nombre = txtBusquedaJugador.Text.ToLower();

            var resultado = listaJugadores
                .Where(j => j.Nombre.ToLower().Contains(nombre))
                .ToList();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = resultado;
        }
    }
}
