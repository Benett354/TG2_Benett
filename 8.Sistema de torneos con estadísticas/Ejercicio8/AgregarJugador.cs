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
    public partial class AgregarJugador : Form
    {
        //listas para almacenar los datos de jugadores y equipos
        List<Jugador> listaJugadores;
        List<Equipo> listaEquipos;

        // Constructor del formulario AgregarJugador, recibe las listas de jugadores y equipos para mostrar y modificar
        public AgregarJugador(List<Jugador> jugadores, List<Equipo> equipos)
        {
            // guardamos las listas recibidas en las variables locales para usarlas en el formulario
            InitializeComponent();
            listaJugadores = jugadores;
            listaEquipos = equipos;
        }

        // Evento de carga del formulario, se ejecuta al abrir el formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            // Mostrar los jugadores registrados en el DataGridView y cargar el ComboBox con los equipos disponibles
            MostrarJugadores();
            cmbEquipo.DataSource = null;
            cmbEquipo.DataSource = listaEquipos;
            cmbEquipo.DisplayMember = "Nombre";
            cmbEquipo.DropDownStyle = ComboBoxStyle.DropDownList;

            //seleccionamos el primer equipo del ComboBox si hay equipos registrados
            if (listaEquipos.Count > 0)
                cmbEquipo.SelectedIndex = 0;
        }

        // Evento del botón "Agregar Jugador", se ejecuta al hacer clic en el botón para agregar un nuevo jugador
        private void btnAgregarJugador_Click(object sender, EventArgs e)
        {
            // Validación de campos: se verifica que los campos de número, nombre y equipo no estén vacíos o en blanco
            if (string.IsNullOrWhiteSpace(txtNumero.Text) ||
        string.IsNullOrWhiteSpace(txtNombre.Text)||
        string.IsNullOrWhiteSpace(cmbEquipo.Text))
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            if (cmbEquipo.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un equipo");
                return;
            }

            //convierte un numeroa entero
            int numero = int.Parse(txtNumero.Text);
            string nombre = txtNombre.Text;
            string equipo = cmbEquipo.SelectedItem.ToString();

            Equipo equipoSeleccionado = (Equipo)cmbEquipo.SelectedItem;
            // revisa que no exista otro jugador con el mismo numero en el mismo equipo
            foreach (Jugador j in listaJugadores)
            {
                if (j.Numero == numero && j.Equipo == equipoSeleccionado.Nombre)
                {
                    MessageBox.Show("Ese número ya existe en ese equipo");
                    return;
                }
            }

            // Si pasa las validaciones, se crea un nuevo jugador con los datos ingresados y se agrega a la lista de jugadores
            Jugador nuevo = new Jugador(numero, nombre, equipoSeleccionado.Nombre);
            listaJugadores.Add(nuevo);

            MostrarJugadores();

            MessageBox.Show("Jugador agregado correctamente");
            // Limpiar los campos de texto para ingresar un nuevo jugador
            txtNumero.Clear();
            txtNombre.Clear();
            txtNumero.Focus();
        }

        // Método para mostrar los jugadores registrados en el DataGridView, ordenados por número de camiseta
        private void MostrarJugadores()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = listaJugadores;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void AgregarJugador_Shown(object sender, EventArgs e)
        {
            txtNumero.Focus(); // por cuestiones de estetica esto servira para que al
                               // abrir el form de ingreso de jugadores automaticamente
                               // se posicione en nuestro primer txt y lo hacemos desde el 
                               // evento Shown, ya que el Load se ejecuta antes de que el
                               // formulario se muestre y no funcionaria este método.
        }

        // Evento del botón "Salir", se ejecuta al hacer clic en el botón para cerrar el formulario
        private void btnsalir_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void txtNumero_KeyPress(object sender, KeyPressEventArgs e)
        {
            // condición para permitir solo números y tecla borrar, ya que estamos pidiendo un número de
            // camiseta, no un nombre o apellido.
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) 
                //IsDigit es para permitir solo números, IsControl es para permitir teclas de control como
                //borrar o retroceso
            {
                e.Handled = true; // Bloquea o cancela la tecla
            }
        }
    }
}
