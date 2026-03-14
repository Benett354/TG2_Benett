using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3.Nomina_y_estadísticas_de_salarios
{
    public partial class Form1 : Form
    {

        // Lista donde se guardan todos los empleados registrados
        List<Empleado> empleados = new List<Empleado>();

        // Guarda la posición del empleado seleccionado en la lista
        // Empieza en -1 porque al inicio no hay ningún empleado seleccionado
        int indexSeleccionado = -1;

        
        public Form1()
        {
            
            InitializeComponent();

            // ---------------- EVENTOS ----------------
            // Aquí enlazamos cada botón con su método correspondiente
            // Esto hace que cuando se haga clic en el botón, se ejecute ese método

            btnAgregar.Click += btnAgregar_Click;       // Botón Agregar
            btnEditar.Click += btnEditar_Click;         // Botón Editar
            btnEliminar.Click += btnEliminar_Click;     // Botón Eliminar
            btnLimpiar.Click += btnLimpiar_Click;       // Botón Limpiar

            btnBuscarId.Click += btnBuscarId_Click;     // Botón buscar por ID
            btnBuscarNombre.Click += btnBuscarNombre_Click; // Botón buscar por nombre

            // Evento que se ejecuta cuando cambia la selección en la lista
            lstEmpleados.SelectedIndexChanged += lstEmpleados_SelectedIndexChanged;

            // Cuando cambia el tipo de pago, se ajustan los campos habilitados
            rbHoras.CheckedChanged += (s, e) => AjustarCampos();
            rbFijo.CheckedChanged += (s, e) => AjustarCampos();

            // ---------------- VALORES POR DEFECTO ----------------
            // Al iniciar el formulario se deja seleccionado "Por Horas"
            rbHoras.Checked = true;

            // Valores iniciales en los cuadros de texto numéricos
            txtHoras.Text = "0";
            txtTarifa.Text = "0";
            txtSalario.Text = "0";

            // Actualiza los reportes al abrir el formulario
            ActualizarReportes();
        }

        // Método que activa o desactiva campos según el tipo de pago
        void AjustarCampos()
        {
            // True si el radio button "Por Horas" está seleccionado
            bool porHoras = rbHoras.Checked;

            // Si es por horas, se habilitan horas y tarifa
            txtHoras.Enabled = porHoras;
            txtTarifa.Enabled = porHoras;

            // Si NO es por horas, entonces se habilita salario fijo
            txtSalario.Enabled = !porHoras;

            // Si es por horas, el salario fijo se pone en 0
            if (porHoras)
            {
                txtSalario.Text = "0";
            }
            else
            {
                // Si es salario fijo, horas y tarifa se ponen en 0
                txtHoras.Text = "0";
                txtTarifa.Text = "0";
            }
        }

        // Método que vuelve a cargar la lista visual de empleados
        void RefrescarLista()
        {
            // Limpia los elementos actuales de la lista
            lstEmpleados.Items.Clear();

            // Recorre toda la lista de empleados
            for (int i = 0; i < empleados.Count; i++)
            {
                // Agrega cada empleado a la lista mostrando:
                // ID - Nombre - Puesto - Sueldo calculado
                lstEmpleados.Items.Add(
                    empleados[i].Id + " - " +
                    empleados[i].Nombre + " - " +
                    empleados[i].Puesto + " - Sueldo: Q" +
                    empleados[i].CalcularPago().ToString("0.00")
                );
            }
        }

        // Método que lee los datos del formulario y construye un objeto Empleado
        // out Empleado emp = devuelve el empleado creado
        // out string error = devuelve el mensaje de error si algo falla
        bool LeerFormulario(out Empleado emp, out string error)
        {
            // Se crea un empleado vacío
            emp = new Empleado();

            // Se inicializa el mensaje de error vacío
            error = "";

            // ---------------- VALIDAR ID ----------------
            int id;

            // Intenta convertir el texto del txtId a número entero
            if (!int.TryParse(txtId.Text.Trim(), out id))
            {
                error = "ID inválido (debe ser número).";
                return false;
            }

            // ---------------- VALIDAR NOMBRE ----------------
            string nombre = txtNombre.Text.Trim();

            // Si está vacío, da error
            if (nombre == "")
            {
                error = "Nombre obligatorio.";
                return false;
            }

            // ---------------- VALIDAR PUESTO ----------------
            string puesto = txtPuesto.Text.Trim();

            // Si está vacío, da error
            if (puesto == "")
            {
                error = "Puesto obligatorio.";
                return false;
            }

            // Verifica qué tipo de pago está seleccionado
            bool porHoras = rbHoras.Checked;

            // Variables numéricas para guardar datos del empleado
            double horas = 0, tarifa = 0, salario = 0;

            // ---------------- VALIDAR SEGÚN TIPO DE PAGO ----------------
            if (porHoras)
            {
                // Si es por horas, validar horas
                if (!double.TryParse(txtHoras.Text.Trim(), out horas) || horas < 0)
                {
                    error = "Horas inválidas.";
                    return false;
                }

                // Validar tarifa
                if (!double.TryParse(txtTarifa.Text.Trim(), out tarifa) || tarifa < 0)
                {
                    error = "Tarifa inválida.";
                    return false;
                }
            }
            else
            {
                // Si es salario fijo, validar salario
                if (!double.TryParse(txtSalario.Text.Trim(), out salario) || salario < 0)
                {
                    error = "Salario inválido.";
                    return false;
                }
            }

            // ---------------- ASIGNAR DATOS AL OBJETO ----------------
            emp.Id = id;
            emp.Nombre = nombre;
            emp.Puesto = puesto;

            // Se guarda el tipo de pago como texto
            emp.TipoPago = porHoras ? "HORAS" : "FIJO";

            // Se asignan los valores capturados
            emp.Horas = horas;
            emp.Tarifa = tarifa;
            emp.SalarioFijo = salario;

            // Todo salió bien
            return true;
        }

        // ---------------- CRUD ----------------
        // CRUD significa: Crear, Leer, Actualizar y Eliminar

        // Botón AGREGAR
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Empleado emp;   // Aquí se guardará el empleado leído del formulario
            string error;   // Aquí se guardará un posible mensaje de error

            // Intenta leer y validar el formulario
            if (!LeerFormulario(out emp, out error))
            {
                MessageBox.Show(error);
                return;
            }

            // Validar que el ID no se repita
            for (int i = 0; i < empleados.Count; i++)
            {
                if (empleados[i].Id == emp.Id)
                {
                    MessageBox.Show("Ya existe un empleado con ese ID.");
                    return;
                }
            }

            // Agrega el empleado a la lista
            empleados.Add(emp);

            // Refresca la lista visual
            RefrescarLista();

            // Limpia el formulario
            Limpiar();

            // Actualiza los reportes
            ActualizarReportes();
        }

        // Botón EDITAR
        private void btnEditar_Click(object sender, EventArgs e)
        {
            // Verifica que haya un empleado seleccionado
            if (indexSeleccionado == -1)
            {
                MessageBox.Show("Selecciona un empleado en la lista.");
                return;
            }

            Empleado emp;
            string error;

            // Lee y valida el formulario otra vez
            if (!LeerFormulario(out emp, out error))
            {
                MessageBox.Show(error);
                return;
            }

            // Si se cambió el ID, revisa que no se repita con otro empleado
            for (int i = 0; i < empleados.Count; i++)
            {
                if (i != indexSeleccionado && empleados[i].Id == emp.Id)
                {
                    MessageBox.Show("Ese ID ya lo tiene otro empleado.");
                    return;
                }
            }

            // Reemplaza el empleado viejo por el nuevo editado
            empleados[indexSeleccionado] = emp;

            // Actualiza lista y reportes
            RefrescarLista();
            ActualizarReportes();
        }

        // Botón ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Verifica que haya selección
            if (indexSeleccionado == -1)
            {
                MessageBox.Show("Selecciona un empleado en la lista.");
                return;
            }

            // Elimina el empleado en la posición seleccionada
            empleados.RemoveAt(indexSeleccionado);

            // Reinicia la selección
            indexSeleccionado = -1;

            // Actualiza pantalla
            RefrescarLista();
            Limpiar();
            ActualizarReportes();
        }

        // Botón LIMPIAR
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        // Método que limpia todos los campos del formulario
        void Limpiar()
        {
            txtId.Text = "";
            txtNombre.Text = "";
            txtPuesto.Text = "";

            // Vuelve a dejar "Por Horas" como opción inicial
            rbHoras.Checked = true;

            txtHoras.Text = "0";
            txtTarifa.Text = "0";
            txtSalario.Text = "0";

            // Limpia campos de búsqueda
            txtBuscarId.Text = "";
            txtBuscarNombre.Text = "";

            // Quita la selección de la lista
            lstEmpleados.ClearSelected();

            // Reinicia el índice seleccionado
            indexSeleccionado = -1;

            // Ajusta los campos según el tipo de pago
            AjustarCampos();
        }

        // ---------------- SELECCIÓN EN LA LISTA ----------------
        private void lstEmpleados_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Si no hay selección, salir
            if (lstEmpleados.SelectedIndex == -1) return;

            // Guardar el índice seleccionado
            indexSeleccionado = lstEmpleados.SelectedIndex;

            // Obtener el empleado correspondiente a esa posición
            Empleado emp = empleados[indexSeleccionado];

            // Mostrar sus datos en los controles
            txtId.Text = emp.Id.ToString();
            txtNombre.Text = emp.Nombre;
            txtPuesto.Text = emp.Puesto;

            // Dependiendo del tipo de pago, cargar los datos en los textbox correctos
            if (emp.TipoPago == "HORAS")
            {
                rbHoras.Checked = true;
                txtHoras.Text = emp.Horas.ToString();
                txtTarifa.Text = emp.Tarifa.ToString();
                txtSalario.Text = "0";
            }
            else
            {
                rbFijo.Checked = true;
                txtSalario.Text = emp.SalarioFijo.ToString();
                txtHoras.Text = "0";
                txtTarifa.Text = "0";
            }

            // Ajusta cuáles campos quedan activos
            AjustarCampos();
        }

        // ---------------- BÚSQUEDAS ----------------

        // Buscar por ID
        private void btnBuscarId_Click(object sender, EventArgs e)
        {
            int id;

            // Validar que el ID buscado sea número
            if (!int.TryParse(txtBuscarId.Text.Trim(), out id))
            {
                MessageBox.Show("ID de búsqueda inválido.");
                return;
            }

            // Buscar el ID en la lista
            for (int i = 0; i < empleados.Count; i++)
            {
                if (empleados[i].Id == id)
                {
                    // Selecciona el empleado encontrado en la lista
                    lstEmpleados.SelectedIndex = i;
                    return;
                }
            }

            // Si no se encontró
            MessageBox.Show("No encontrado.");
        }

        // Buscar por nombre
        private void btnBuscarNombre_Click(object sender, EventArgs e)
        {
            // Convierte a minúsculas para comparar sin importar mayúsculas/minúsculas
            string nombre = txtBuscarNombre.Text.Trim().ToLower();

            // Validar que no esté vacío
            if (nombre == "")
            {
                MessageBox.Show("Escribe un nombre para buscar.");
                return;
            }

            // Buscar coincidencia parcial con Contains
            for (int i = 0; i < empleados.Count; i++)
            {
                if (empleados[i].Nombre.ToLower().Contains(nombre))
                {
                    // Selecciona el primer empleado que coincida
                    lstEmpleados.SelectedIndex = i;
                    return;
                }
            }

            // Si no se encontró
            MessageBox.Show("No encontrado.");
        }

        // ---------------- REPORTES ----------------

        // Método que calcula y muestra estadísticas de salarios
        void ActualizarReportes()
        {
            // Si no hay empleados registrados
            if (empleados.Count == 0)
            {
                // Se ponen valores en cero o guiones
                lblTotal.Text = "0";
                lblPromedio.Text = "0";
                lblMayor.Text = "-";
                lblMenor.Text = "-";
                lblArriba.Text = "0";
                lblAbajo.Text = "0";
                return;
            }

            // 1) TOTAL DE NÓMINA
            // Acumulador que va sumando el pago de cada empleado
            double total = 0;

            for (int i = 0; i < empleados.Count; i++)
            {
                double pago = empleados[i].CalcularPago();
                total = total + pago;
            }

            // 2) PROMEDIO
            // Se divide el total entre la cantidad de empleados
            double promedio = total / empleados.Count;

            // 3) MAYOR Y MENOR SALARIO
            // Se toma primero al empleado 0 como referencia inicial
            Empleado mayor = empleados[0];
            Empleado menor = empleados[0];

            // Se recorre desde la posición 1 para comparar
            for (int i = 1; i < empleados.Count; i++)
            {
                // Si el pago actual es mayor que el del mayor guardado, se actualiza
                if (empleados[i].CalcularPago() > mayor.CalcularPago())
                    mayor = empleados[i];

                // Si el pago actual es menor que el del menor guardado, se actualiza
                if (empleados[i].CalcularPago() < menor.CalcularPago())
                    menor = empleados[i];
            }

            // 4) CONTAR CUÁNTOS ESTÁN ARRIBA Y ABAJO DEL PROMEDIO
            int arriba = 0;
            int abajo = 0;

            for (int i = 0; i < empleados.Count; i++)
            {
                double pago = empleados[i].CalcularPago();

                if (pago > promedio) arriba++;
                if (pago < promedio) abajo++;
            }

            // 5) MOSTRAR RESULTADOS EN LOS LABELS
            lblTotal.Text = total.ToString("0.00");
            lblPromedio.Text = promedio.ToString("0.00");
            lblMayor.Text = mayor.Nombre + " = " + mayor.CalcularPago().ToString("0.00");
            lblMenor.Text = menor.Nombre + " = " + menor.CalcularPago().ToString("0.00");
            lblArriba.Text = arriba.ToString();
            lblAbajo.Text = abajo.ToString();
        }


        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void lblAbajo_Click(object sender, EventArgs e)
        {

        }
    }
}
