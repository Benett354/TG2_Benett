using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _6.Control_de_asistencia_con_métricas
{

    public partial class Form1 : Form
    {
        // ------------------ LISTAS PRINCIPALES ------------------
        // Aquí se almacenan los estudiantes, las sesiones y las asistencias registradas
        List<Estudiante> estudiantes = new List<Estudiante>();
        List<Sesion> sesiones = new List<Sesion>();
        List<Asistencia> asistencias = new List<Asistencia>();

        // Variables que sirven para generar IDs automáticos
        int nextEstId = 1;
        int nextSesId = 1;

        // Constructor del formulario
        public Form1()
        {

            InitializeComponent();

            // Configuración del NumericUpDown para porcentaje mínimo de asistencia
            nudMinimo.Minimum = 0;     // Valor mínimo permitido
            nudMinimo.Maximum = 100;   // Valor máximo permitido
            nudMinimo.Value = 75;      // Valor inicial por defecto

            // Permite que el DataGridView genere sus columnas automáticamente
            dgvReporte.AutoGenerateColumns = true;
            dgvBusqueda.AutoGenerateColumns = true;

            // Carga las listas y combos al iniciar el formulario
            RefrescarListasYCombos();
        }

        // ------------------ REFRESCAR UI ------------------
        // Este método actualiza los ListBox y ComboBox con la información más reciente
        void RefrescarListasYCombos()
        {
            // Recarga la lista visual de estudiantes
            lstEstudiantes.DataSource = null;
            lstEstudiantes.DataSource = estudiantes;

            // Recarga la lista visual de sesiones
            lstSesiones.DataSource = null;
            lstSesiones.DataSource = sesiones;

            // Recarga el combo para registrar asistencia por estudiante
            cboEstudiante.DataSource = null;
            cboEstudiante.DataSource = estudiantes;

            // Recarga el combo para registrar asistencia por sesión
            cboSesion.DataSource = null;
            cboSesion.DataSource = sesiones;

            // Recarga el combo usado para buscar asistencia por estudiante
            cboBuscarEst.DataSource = null;
            cboBuscarEst.DataSource = estudiantes;
        }

        // ------------------ AGREGAR ESTUDIANTE ------------------
        private void btnAddEstudiante_Click_1(object sender, EventArgs e)
        {
            // Se leen los datos escritos en los TextBox
            string carne = txtCarne.Text.Trim();
            string nombre = txtNombre.Text.Trim();

            // Validación: si falta carné o nombre, se muestra mensaje
            if (carne == "" || nombre == "")
            {
                MessageBox.Show("Ingrese carné y nombre.");
                return;
            }

            // Validación: revisar que el carné no se repita
            for (int i = 0; i < estudiantes.Count; i++)
            {
                if (estudiantes[i].Carne.Equals(carne, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Ese carné ya existe.");
                    return;
                }
            }

            // Se crea un nuevo objeto Estudiante
            Estudiante est = new Estudiante();

            // Se asigna un ID automático
            est.Id = nextEstId;
            nextEstId++;

            // Se asignan los datos ingresados
            est.Carne = carne;
            est.Nombre = nombre;

            // Se guarda el estudiante en la lista
            estudiantes.Add(est);

            // Se limpian los cuadros de texto
            txtCarne.Clear();
            txtNombre.Clear();

            // Se actualizan listas y combos
            RefrescarListasYCombos();
        }

        // ------------------ AGREGAR SESIÓN ------------------
        private void btnAddSesion_Click_1(object sender, EventArgs e)
        {
            // Se obtiene la fecha seleccionada
            DateTime fecha = dtpFecha.Value.Date;

            // Se obtiene el tema escrito
            string tema = txtTema.Text.Trim();

            // Validación: el tema no puede ir vacío
            if (tema == "")
            {
                MessageBox.Show("Ingrese el tema.");
                return;
            }

            // Se crea una nueva sesión
            Sesion ses = new Sesion();

            // Se asigna ID automático
            ses.Id = nextSesId;
            nextSesId++;

            // Se guardan fecha y tema
            ses.Fecha = fecha;
            ses.Tema = tema;

            // Se agrega a la lista de sesiones
            sesiones.Add(ses);

            // Se limpia el TextBox del tema
            txtTema.Clear();

            // Se actualiza la interfaz
            RefrescarListasYCombos();
        }

        // ------------------ REGISTRAR ASISTENCIA ------------------
        private void btnRegistrar_Click_1(object sender, EventArgs e)
        {
            // Verifica que haya un estudiante y una sesión seleccionados
            if (cboEstudiante.SelectedItem == null || cboSesion.SelectedItem == null)
            {
                MessageBox.Show("Seleccione estudiante y sesión.");
                return;
            }

            // Convierte el elemento seleccionado del combo a tipo Estudiante
            Estudiante est = (Estudiante)cboEstudiante.SelectedItem;

            // Convierte el elemento seleccionado del combo a tipo Sesion
            Sesion ses = (Sesion)cboSesion.SelectedItem;

            // Guarda si el CheckBox de presente está marcado o no
            bool presente = chkPresente.Checked;

            // Variable para buscar si esa asistencia ya existía antes
            Asistencia encontrada = null;

            // Se recorre la lista de asistencias para ver si ya existe ese registro
            for (int i = 0; i < asistencias.Count; i++)
            {
                if (asistencias[i].EstudianteId == est.Id && asistencias[i].SesionId == ses.Id)
                {
                    encontrada = asistencias[i];
                    break;
                }
            }

            // Si no existe, se crea una nueva asistencia
            if (encontrada == null)
            {
                Asistencia a = new Asistencia();
                a.EstudianteId = est.Id;
                a.SesionId = ses.Id;
                a.Presente = presente;
                asistencias.Add(a);
            }
            else
            {
                // Si ya existe, solo se actualiza el estado
                encontrada.Presente = presente;
            }

            // Mensaje de confirmación
            MessageBox.Show("Asistencia registrada/actualizada.");
        }

        // ------------------ GENERAR REPORTE ------------------
        private void btnReporte_Click_1(object sender, EventArgs e)
        {
            // Guarda la cantidad total de sesiones registradas
            int totalSesiones = sesiones.Count;

            // Si no hay sesiones, no se puede generar reporte
            if (totalSesiones == 0)
            {
                MessageBox.Show("Primero agregue al menos 1 sesión.");
                return;
            }

            // Lista donde se guardarán las filas del reporte
            List<ReporteFila> reporte = new List<ReporteFila>();

            // Variables para encontrar mayor y menor porcentaje de asistencia
            double mayorPorc = -1;
            double menorPorc = 101;
            string mayorNombre = "-";
            string menorNombre = "-";

            // Se obtiene el porcentaje mínimo requerido desde el NumericUpDown
            double minimo = (double)nudMinimo.Value;

            // Contador de estudiantes que no cumplen el mínimo
            int noCumplen = 0;

            // Recorremos cada estudiante
            for (int i = 0; i < estudiantes.Count; i++)
            {
                Estudiante est = estudiantes[i];

                // Contador de asistencias presentes de ese estudiante
                int presentes = 0;

                // Recorremos todas las asistencias para contar las del estudiante actual
                for (int j = 0; j < asistencias.Count; j++)
                {
                    if (asistencias[j].EstudianteId == est.Id && asistencias[j].Presente == true)
                    {
                        presentes++;
                    }
                }

                // Cálculo del porcentaje de asistencia
                double division = (double)presentes / (double)totalSesiones;
                double porcentaje = division * 100.0;

                // Redondea a 2 decimales
                porcentaje = Math.Round(porcentaje, 2);

                // Se crea una fila del reporte con los datos del estudiante
                ReporteFila fila = new ReporteFila();
                fila.Carne = est.Carne;
                fila.Nombre = est.Nombre;
                fila.Presentes = presentes;
                fila.TotalSesiones = totalSesiones;
                fila.Porcentaje = porcentaje;

                // Se agrega la fila a la lista del reporte
                reporte.Add(fila);

                // Revisa si este porcentaje es el mayor
                if (porcentaje > mayorPorc)
                {
                    mayorPorc = porcentaje;
                    mayorNombre = est.Carne + " - " + est.Nombre + " (" + porcentaje + "%)";
                }

                // Revisa si este porcentaje es el menor
                if (porcentaje < menorPorc)
                {
                    menorPorc = porcentaje;
                    menorNombre = est.Carne + " - " + est.Nombre + " (" + porcentaje + "%)";
                }

                // Revisa si no cumple el mínimo requerido
                if (porcentaje < minimo)
                {
                    noCumplen++;
                }
            }

            // Muestra el reporte en el DataGridView
            dgvReporte.DataSource = null;
            dgvReporte.DataSource = reporte;

            // Muestra resultados en los labels
            lblMayor.Text = "Mayor asistencia: " + mayorNombre;
            lblMenor.Text = "Menor asistencia: " + menorNombre;
            lblNoCumplen.Text = "No cumplen mínimo (" + minimo + "%): " + noCumplen;
        }

        // ------------------ BUSCAR POR ESTUDIANTE ------------------
        private void btnBuscarEst_Click_1(object sender, EventArgs e)
        {
            // Si no hay estudiante seleccionado, se sale del método
            if (cboBuscarEst.SelectedItem == null) return;

            // Obtiene el estudiante seleccionado
            Estudiante est = (Estudiante)cboBuscarEst.SelectedItem;

            // Lista donde se guardarán los resultados de búsqueda
            List<BusquedaFila> salida = new List<BusquedaFila>();

            // Recorre cada sesión existente
            for (int i = 0; i < sesiones.Count; i++)
            {
                Sesion ses = sesiones[i];

                // Variables para saber si estuvo presente y si existe registro
                bool presente = false;
                bool hayRegistro = false;

                // Busca la asistencia de ese estudiante en esa sesión
                for (int j = 0; j < asistencias.Count; j++)
                {
                    if (asistencias[j].EstudianteId == est.Id && asistencias[j].SesionId == ses.Id)
                    {
                        hayRegistro = true;
                        presente = asistencias[j].Presente;
                        break;
                    }
                }

                // Se crea una fila con la información encontrada
                BusquedaFila fila = new BusquedaFila();
                fila.Fecha = ses.Fecha.ToString("yyyy-MM-dd");
                fila.Sesion = ses.Tema;
                fila.Carne = est.Carne;
                fila.Nombre = est.Nombre;

                // Se indica si estuvo presente, no estuvo o no hay registro
                if (hayRegistro == false)
                    fila.Presente = "Sin registro";
                else
                    fila.Presente = presente ? "Sí" : "No";

                // Se agrega la fila a la salida
                salida.Add(fila);
            }

            // Muestra los resultados en el DataGridView de búsqueda
            dgvBusqueda.DataSource = null;
            dgvBusqueda.DataSource = salida;
        }

        // ------------------ BUSCAR POR FECHA ------------------
        private void btnBuscarFecha_Click_1(object sender, EventArgs e)
        {
            // Obtiene la fecha seleccionada para búsqueda
            DateTime fecha = dtpBuscarFecha.Value.Date;

            // Lista para guardar las sesiones encontradas en esa fecha
            List<Sesion> sesionesDia = new List<Sesion>();

            // Buscar sesiones que coincidan con la fecha
            for (int i = 0; i < sesiones.Count; i++)
            {
                if (sesiones[i].Fecha.Date == fecha)
                    sesionesDia.Add(sesiones[i]);
            }

            // Si no hay sesiones en esa fecha, muestra mensaje
            if (sesionesDia.Count == 0)
            {
                MessageBox.Show("No hay sesiones en esa fecha.");
                dgvBusqueda.DataSource = null;
                return;
            }

            // Lista de resultados a mostrar
            List<BusquedaFila> salida = new List<BusquedaFila>();

            // Recorre cada sesión encontrada en esa fecha
            for (int s = 0; s < sesionesDia.Count; s++)
            {
                Sesion ses = sesionesDia[s];

                // Recorre cada estudiante
                for (int e2 = 0; e2 < estudiantes.Count; e2++)
                {
                    Estudiante est = estudiantes[e2];

                    bool presente = false;
                    bool hayRegistro = false;

                    // Busca si existe asistencia de ese estudiante en esa sesión
                    for (int a = 0; a < asistencias.Count; a++)
                    {
                        if (asistencias[a].EstudianteId == est.Id && asistencias[a].SesionId == ses.Id)
                        {
                            hayRegistro = true;
                            presente = asistencias[a].Presente;
                            break;
                        }
                    }

                    // Crea una fila con los resultados
                    BusquedaFila fila = new BusquedaFila();
                    fila.Fecha = ses.Fecha.ToString("yyyy-MM-dd");
                    fila.Sesion = ses.Tema;
                    fila.Carne = est.Carne;
                    fila.Nombre = est.Nombre;

                    // Muestra el estado de asistencia
                    if (hayRegistro == false)
                        fila.Presente = "Sin registro";
                    else
                        fila.Presente = presente ? "Sí" : "No";

                    // Agrega la fila a la lista de salida
                    salida.Add(fila);
                }
            }

            // Muestra los resultados en la tabla
            dgvBusqueda.DataSource = null;
            dgvBusqueda.DataSource = salida;
        }
    }
}