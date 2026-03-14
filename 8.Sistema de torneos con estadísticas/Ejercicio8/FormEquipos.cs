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
    public partial class FormEquipos : Form
    {
        // Lista para almacenar los equipos registrados
        List<Equipo> listaEquipos;

        // Constructor del formulario FormEquipos, recibe la lista de equipos para mostrar y modificar
        public FormEquipos(List<Equipo> equipos)
        {
            InitializeComponent();
            listaEquipos = equipos;
        }

        // Evento de carga del formulario, se ejecuta al abrir el formulario
        private void FormEquipos_Load(object sender, EventArgs e)
        {
            MostrarEquipos();
        }

        // Evento del botón "Salir", se ejecuta al hacer clic en el botón para cerrar el formulario
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close(); // Cierra el formulario actual, que es el FormEquipos
        }

        // Evento del botón "Agregar Equipo", se ejecuta al hacer clic en el botón para agregar un nuevo equipo a la lista
        private void btnAgregarEquipo_Click(object sender, EventArgs e)
        {
            // Validación para asegurarse de que el campo de texto no esté vacío o contenga solo espacios en blanco
            if (string.IsNullOrWhiteSpace(txtNombreEquipo.Text))
            {
                MessageBox.Show("Ingrese nombre del equipo");
                return;
            }

            string nombre = txtNombreEquipo.Text;

            // Revisa si el equipo ya existe
            foreach (Equipo j in listaEquipos)
            {
                if (j.Nombre.ToLower() == nombre.ToLower())
                {
                    MessageBox.Show("El equipo ya existe");
                    return;
                }
            }
            Equipo nuevo = new Equipo(nombre);
            listaEquipos.Add(nuevo);

            MostrarEquipos();

            txtNombreEquipo.Clear();
            txtNombreEquipo.Focus();
        }

        // Método para mostrar los equipos registrados en el DataGridView, ordenados por puntos y diferencia de goles
        private void MostrarEquipos()
        {
            //
            var tabla = listaEquipos
                //ordena los puntos de mayoa menor
                .OrderByDescending(e => e.Puntos)
                .ThenByDescending(e => (e.GolesAFavor - e.GolesEnContra))
                .ToList();

            dataGridViewEquipos.DataSource = null;
            dataGridViewEquipos.DataSource = tabla;
        }

        
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            MostrarEquipos();//vuelve a mostrar los equipos actualizados
        }
    }
}
