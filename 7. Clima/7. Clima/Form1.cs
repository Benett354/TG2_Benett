using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _7.Clima
{
    // Esta clase representa el formulario principal del programa
    public partial class Form1 : Form
    {
        // Lista donde se guardan todos los registros del clima
        List<RegistroClima> lista = new List<RegistroClima>();

        // Constructor del formulario
        public Form1()
        {
            // Inicializa todos los controles creados en el diseñador
            InitializeComponent();
        }

        // Evento Load del formulario
        // Actualmente está vacío, no realiza ninguna acción
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // Método para mostrar en el DataGridView todos los registros guardados en la lista
        private void MostrarDatos()
        {
            // Limpia todas las filas actuales de la tabla
            dgvClima.Rows.Clear();

            // Recorre la lista de registros
            for (int i = 0; i < lista.Count; i++)
            {
                // Agrega una fila al DataGridView con fecha, temp máxima y temp mínima
                dgvClima.Rows.Add(
                    lista[i].Fecha.ToShortDateString(),
                    lista[i].TempMax,
                    lista[i].TempMin
                );
            }
        }

        // Método para limpiar los controles del formulario
        private void Limpiar()
        {
            // Limpia los cuadros de texto
            txtMax.Clear();
            txtMin.Clear();
            txtUmbral.Clear();

            // Coloca la fecha actual en el DateTimePicker
            dtpFecha.Value = DateTime.Now;

            // Lleva el cursor al cuadro de temperatura máxima
            txtMax.Focus();
        }

        // Método para validar los datos antes de guardar o editar
        private bool Validar()
        {
            // Variables para guardar las temperaturas convertidas
            double max, min;

            // Verifica que los cuadros no estén vacíos
            if (txtMax.Text == "" || txtMin.Text == "")
            {
                MessageBox.Show("Complete las temperaturas");
                return false;
            }

            // Verifica que la temperatura máxima sea un número válido
            if (!double.TryParse(txtMax.Text, out max))
            {
                MessageBox.Show("La temperatura máxima no es válida");
                return false;
            }

            // Verifica que la temperatura mínima sea un número válido
            if (!double.TryParse(txtMin.Text, out min))
            {
                MessageBox.Show("La temperatura mínima no es válida");
                return false;
            }

            // Verifica que la temperatura mínima no sea mayor que la máxima
            if (min > max)
            {
                MessageBox.Show("La mínima no puede ser mayor que la máxima");
                return false;
            }

            // Si todo está bien, retorna true
            return true;
        }

        // Botón Agregar
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Si los datos no son válidos, se detiene
            if (!Validar())
                return;

            // Se obtienen los datos ingresados
            DateTime fecha = dtpFecha.Value.Date;
            double max = Convert.ToDouble(txtMax.Text);
            double min = Convert.ToDouble(txtMin.Text);

            // Verifica si ya existe un registro con la misma fecha
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].Fecha.Date == fecha)
                {
                    MessageBox.Show("Ya existe un registro en esa fecha");
                    return;
                }
            }

            // Crea un nuevo objeto RegistroClima
            RegistroClima r = new RegistroClima(fecha, max, min);

            // Lo agrega a la lista
            lista.Add(r);

            // Actualiza la tabla y limpia los controles
            MostrarDatos();
            Limpiar();
        }

        // Botón Editar
        private void btnEditar_Click(object sender, EventArgs e)
        {
            // Verifica que haya una fila seleccionada
            if (dgvClima.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un registro");
                return;
            }

            // Valida los datos antes de editar
            if (!Validar())
                return;

            // Obtiene el índice de la fila seleccionada
            int fila = dgvClima.CurrentRow.Index;

            // Verifica que el índice sea válido dentro de la lista
            if (fila >= 0 && fila < lista.Count)
            {
                // Actualiza los datos del registro seleccionado
                lista[fila].Fecha = dtpFecha.Value.Date;
                lista[fila].TempMax = Convert.ToDouble(txtMax.Text);
                lista[fila].TempMin = Convert.ToDouble(txtMin.Text);

                // Vuelve a mostrar los datos actualizados
                MostrarDatos();
                Limpiar();
            }
        }

        // Botón Eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Verifica que haya una fila seleccionada
            if (dgvClima.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un registro");
                return;
            }

            // Obtiene el índice de la fila actual
            int fila = dgvClima.CurrentRow.Index;

            // Verifica que el índice exista dentro de la lista
            if (fila >= 0 && fila < lista.Count)
            {
                // Elimina el registro de la lista
                lista.RemoveAt(fila);

                // Actualiza la tabla y limpia los controles
                MostrarDatos();
                Limpiar();
            }
        }

        // Evento que se ejecuta al hacer clic en una celda del DataGridView
        private void dgvClima_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica que la fila seleccionada exista en la lista
            if (e.RowIndex >= 0 && e.RowIndex < lista.Count)
            {
                // Carga los datos del registro seleccionado en los controles
                dtpFecha.Value = lista[e.RowIndex].Fecha;
                txtMax.Text = lista[e.RowIndex].TempMax.ToString();
                txtMin.Text = lista[e.RowIndex].TempMin.ToString();
            }
        }

        // Botón Buscar por fecha
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // Obtiene la fecha seleccionada para buscar
            DateTime fechaBuscada = dtpBuscar.Value.Date;

            // Limpia la tabla antes de mostrar resultados
            dgvClima.Rows.Clear();

            // Recorre todos los registros
            for (int i = 0; i < lista.Count; i++)
            {
                // Si la fecha coincide, muestra el registro
                if (lista[i].Fecha.Date == fechaBuscada)
                {
                    dgvClima.Rows.Add(
                        lista[i].Fecha.ToShortDateString(),
                        lista[i].TempMax,
                        lista[i].TempMin
                    );
                }
            }
        }

        // Botón Mostrar todos
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            // Vuelve a cargar todos los registros en la tabla
            MostrarDatos();
        }

        // Botón calcular promedio por rango de fechas
        private void btnPromedio_Click(object sender, EventArgs e)
        {
            // Obtiene la fecha de inicio y fecha final
            DateTime inicio = dtpInicio.Value.Date;
            DateTime fin = dtpFin.Value.Date;

            // Variables para acumular la suma y contar registros
            double suma = 0;
            int contador = 0;

            // Recorre todos los registros guardados
            for (int i = 0; i < lista.Count; i++)
            {
                // Verifica si la fecha del registro está dentro del rango
                if (lista[i].Fecha.Date >= inicio && lista[i].Fecha.Date <= fin)
                {
                    // Calcula el promedio del día
                    double promedioDia = (lista[i].TempMax + lista[i].TempMin) / 2;

                    // Lo suma al acumulador
                    suma = suma + promedioDia;

                    // Cuenta cuántos registros entraron en el rango
                    contador++;
                }
            }

            // Si no hubo registros en ese rango
            if (contador == 0)
            {
                lblPromedio.Text = "Promedio: No hay datos";
            }
            else
            {
                // Calcula el promedio general
                double promedio = suma / contador;

                // Lo muestra en el label con 2 decimales
                lblPromedio.Text = "Promedio: " + promedio.ToString("0.00");
            }
        }

        // Botón para encontrar el día más caluroso y el más frío
        private void btnMayorMenor_Click(object sender, EventArgs e)
        {
            // Si no hay registros, no se puede calcular
            if (lista.Count == 0)
            {
                MessageBox.Show("No hay registros");
                return;
            }

            // Se toma el primer registro como referencia inicial
            RegistroClima mayor = lista[0];
            RegistroClima menor = lista[0];

            // Se recorren los demás registros
            for (int i = 1; i < lista.Count; i++)
            {
                // Si la temperatura máxima actual es mayor, se actualiza
                if (lista[i].TempMax > mayor.TempMax)
                {
                    mayor = lista[i];
                }

                // Si la temperatura mínima actual es menor, se actualiza
                if (lista[i].TempMin < menor.TempMin)
                {
                    menor = lista[i];
                }
            }

            // Muestra el día más caluroso y el más frío
            lblMayor.Text = "Día más caluroso: " + mayor.Fecha.ToShortDateString() + " - " + mayor.TempMax;
            lblMenor.Text = "Día más frío: " + menor.Fecha.ToShortDateString() + " - " + menor.TempMin;
        }

        // Botón contar días que superan un umbral
        private void btnContar_Click(object sender, EventArgs e)
        {
            // Variable para guardar el umbral
            double umbral;

            // Contador de días que superan ese valor
            int contador = 0;

            // Valida que el umbral sea un número
            if (!double.TryParse(txtUmbral.Text, out umbral))
            {
                MessageBox.Show("Ingrese un umbral válido");
                return;
            }

            // Recorre todos los registros
            for (int i = 0; i < lista.Count; i++)
            {
                // Si la temperatura máxima supera el umbral, cuenta ese día
                if (lista[i].TempMax > umbral)
                {
                    contador++;
                }
            }

            // Muestra el resultado en el label
            lblUmbral.Text = "Días sobre umbral: " + contador;
        }

        // Botón limpiar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Llama al método que limpia los controles
            Limpiar();
        }

        // Evento Load que configura el DataGridView al abrir el formulario
        private void Form1_Load_1(object sender, EventArgs e)
        {
            // Agrega las columnas manualmente a la tabla
            dgvClima.Columns.Add("Fecha", "Fecha");
            dgvClima.Columns.Add("Max", "Temp. Máxima");
            dgvClima.Columns.Add("Min", "Temp. Mínima");

            // Configuración visual de la tabla
            dgvClima.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // Selecciona toda la fila
            dgvClima.MultiSelect = false; // Solo permite una fila a la vez
            dgvClima.AllowUserToAddRows = false; // Evita que el usuario agregue filas manualmente
        }
    }
}