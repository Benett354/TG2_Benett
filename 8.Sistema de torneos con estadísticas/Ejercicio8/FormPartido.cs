using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Ejercicio8
{
    public partial class FormPartido : Form
    {
        // LISTAS para almacenar los datos de jugadores, equipos y partidos
        List<Jugador> listaJugadores;
        List<Equipo> listaEquipos;
        List<Partido> listaPartidos;

        // Constructor del formulario FormPartido, recibe las listas de equipos, partidos y jugadores
        public FormPartido(List<Equipo> equipos, List<Partido> partidos, List<Jugador> jugadores)
        {
            //guardamos
            InitializeComponent();
            listaEquipos = equipos;
            listaPartidos = partidos;
            listaJugadores = jugadores;
        }

        // Evento de carga del formulario, se ejecuta al abrir el formulario
        private void FormPartido_Load(object sender, EventArgs e)
        {
            // Mostrar los partidos registrados en el DataGridView
            MostrarPartidos();
            cmbEquipo1.SelectedIndexChanged += cmbEquipo1_SelectedIndexChanged;
            cmbEquipo2.SelectedIndexChanged += cmbEquipo2_SelectedIndexChanged;
            cmbEquipo1.DataSource = listaEquipos.ToList();
            cmbEquipo1.DisplayMember = "Nombre";

            // Cargar el segundo ComboBox con los mismos equipos
            cmbEquipo2.DataSource = listaEquipos.ToList();
            cmbEquipo2.DisplayMember = "Nombre";

            // Configurar los ComboBox para que no permitan escribir texto
            cmbEquipo1.SelectedIndex = -1;
            cmbEquipo2.SelectedIndex = -1;
        }

        // Evento del botón "Agregar Partido", se ejecuta al hacer clic en el botón para registrar un nuevo partido
        private void btnAgregarPartido_Click(object sender, EventArgs e)
        {
            // VALIDACIONES
            if (cmbEquipo1.SelectedItem == null || cmbEquipo2.SelectedItem == null)
            {
                MessageBox.Show("Seleccione ambos equipos");
                return;
            }
            // VALIDAR GOLES
            if (txtGoles1.Text == "" || txtGoles2.Text == "")
            {
                MessageBox.Show("Ingrese los goles de ambos equipos");
                return;
            }
            // VALIDAR QUE LOS GOLES SEAN NÚMEROS
            Equipo e1 = (Equipo)cmbEquipo1.SelectedItem;
            Equipo e2 = (Equipo)cmbEquipo2.SelectedItem;

            // VALIDAR QUE LOS EQUIPOS SEAN DISTINTOS
            if (e1 == e2)
            {
                MessageBox.Show("Un equipo no puede jugar contra sí mismo");
                return;
            }

            // VALIDAR QUE EL PARTIDO NO HAYA SIDO REGISTRADO ANTERIORMENTE
            foreach (Partido p in listaPartidos)
            {
                if ((p.Equipo1 == e1 && p.Equipo2 == e2) ||
                    (p.Equipo1 == e2 && p.Equipo2 == e1))
                {
                    MessageBox.Show("Ese partido ya fue registrado");
                    return;
                }
            }
            // VALIDAR QUE LOS GOLES SEAN NÚMEROS
            int g1 = int.Parse(txtGoles1.Text);
            int g2 = int.Parse(txtGoles2.Text);

            Partido nuevo = new Partido(e1, e2, g1, g2);
            listaPartidos.Add(nuevo);

            // ACTUALIZAR GOLES EQUIPOS
            e1.GolesAFavor += g1;
            e1.GolesEnContra += g2;

            // ACTUALIZAR GOLES EQUIPOS
            e2.GolesAFavor += g2;
            e2.GolesEnContra += g1;

            // ACTUALIZAR PUNTOS
            if (g1 > g2)
                e1.Puntos += 3;
            else if (g2 > g1)
                e2.Puntos += 3;
            else
            {
                e1.Puntos += 1;
                e2.Puntos += 1;
            }

            // GOLES EQUIPO 1
            List<Jugador> jugadoresEquipo1 = listaJugadores
                .Where(j => j.Equipo == e1.Nombre)
                .ToList();

            // SI SOLO HAY UN JUGADOR, SE LE ASIGNAN TODOS LOS GOLES
            if (jugadoresEquipo1.Count == 1)
            {
                // SOLO UN JUGADOR
                jugadoresEquipo1[0].Goles += g1;
                txtGolesJugador1.Text = g1.ToString();
            }
            else
            {
                int restantes = g1;
                // SI HAY MÁS DE UN JUGADOR, SE ASIGNAN LOS GOLES MANUALMENTE
                if (cmbJugador1.SelectedItem != null && txtGolesJugador1.Text != "")
                {
                    Jugador j1 = (Jugador)cmbJugador1.SelectedItem;
                    int goles1 = int.Parse(txtGolesJugador1.Text);

                    // VALIDAR QUE LOS GOLES DEL JUGADOR NO SUPEREN LOS GOLES DEL EQUIPO
                    if (goles1 > g1)
                    {
                        MessageBox.Show("Los goles del jugador no pueden superar los del equipo");
                        return;
                    }

                    j1.Goles += goles1;
                    restantes -= goles1;

                    // BUSCAR OTRO JUGADOR DISTINTO
                    Jugador otro = jugadoresEquipo1.FirstOrDefault(j => j != j1);

                    if (otro != null)
                    {
                        otro.Goles += restantes;
                    }
                }
            }


            // GOLES EQUIPO 2
            List<Jugador> jugadoresEquipo2 = listaJugadores
                .Where(j => j.Equipo == e2.Nombre)
                .ToList();

            if (jugadoresEquipo2.Count == 1)
            {
                jugadoresEquipo2[0].Goles += g2;
                txtGolesJugador2.Text = g2.ToString();
            }
            else
            {
                int restantes = g2;

                // SI HAY MÁS DE UN JUGADOR, SE ASIGNAN LOS GOLES MANUALMENTE
                if (cmbJugador2.SelectedItem != null && txtGolesJugador2.Text != "")
                {
                    Jugador j2 = (Jugador)cmbJugador2.SelectedItem;
                    int goles2 = int.Parse(txtGolesJugador2.Text);

                    if (goles2 > g2)
                    {
                        MessageBox.Show("Los goles del jugador no pueden superar los del equipo");
                        return;
                    }

                    j2.Goles += goles2;
                    restantes -= goles2;

                    Jugador otro = jugadoresEquipo2.FirstOrDefault(j => j != j2);

                    if (otro != null)
                    {
                        otro.Goles += restantes;
                    }
                }
            
        }

            MessageBox.Show("Partido registrado correctamente");

            MostrarPartidos();

            // LIMPIAR CAMPOS
            txtGoles1.Clear();
            txtGoles2.Clear();
            txtGolesJugador1.Clear();
            txtGolesJugador2.Clear();
        }

        // Método para mostrar los partidos registrados en el DataGridView
        private void MostrarPartidos()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = listaPartidos;
        }

        // Evento del botón "Actualizar", se ejecuta al hacer clic en el botón para refrescar la lista de partidos en el DataGridView
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            MostrarPartidos();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // CARGAR JUGADORES EQUIPO 1
        private void cmbEquipo1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEquipo1.SelectedItem == null) return;

            Equipo equipo = (Equipo)cmbEquipo1.SelectedItem;

            var jugadoresEquipo = listaJugadores
                .Where(j => j.Equipo == equipo.Nombre)
                .ToList();
            // CARGAR JUGADORES EN EL COMBOBOX
            cmbJugador1.DataSource = null;
            cmbJugador1.DataSource = jugadoresEquipo;
            cmbJugador1.DisplayMember = "Nombre";

            // SI SOLO HAY UN JUGADOR
            if (jugadoresEquipo.Count == 1)
            {
                txtGolesJugador1.ReadOnly = true;
            }
            else
            {
                txtGolesJugador1.ReadOnly = false;
            }
        }


        // CARGAR JUGADORES EQUIPO 2
        private void cmbEquipo2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEquipo2.SelectedItem == null) return;

            Equipo equipo = (Equipo)cmbEquipo2.SelectedItem;

            var jugadoresEquipo = listaJugadores
                .Where(j => j.Equipo == equipo.Nombre)
                .ToList();

            cmbJugador2.DataSource = null;
            cmbJugador2.DataSource = jugadoresEquipo;
            cmbJugador2.DisplayMember = "Nombre";

            // SI SOLO HAY UN JUGADOR
            if (jugadoresEquipo.Count == 1)
            {
                txtGolesJugador2.ReadOnly = true;
            }
            else
            {
                txtGolesJugador2.ReadOnly = false;
            }
        }

        
        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}