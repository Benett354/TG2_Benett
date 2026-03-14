using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio1
{
    public partial class Form1 : Form
    {
        //Aqui estan las listas que guardaran toda la informacion
        private List<Estudiantes> estudiantes = new List<Estudiantes>();
        private List<Cursos> cursos=new List<Cursos>();
        private List<Notas> notas=new List<Notas>();

        //el Nextid es para asignar un id unico a cada registro de nota
        private int nextId = 1;
        //esta variable guardara el id del registro que se ha seleccionado para editar o eliminar
        private int idSeleccionado = -1;
        //esta variable guardara el codigo del curso seleccionado para mostrar sus notas
        private string asignatura;

        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        //metodos para preparar la tabla, refrescarla, limpiar las casillas, actualizar los reportes,
        //  mostrar las notas de un estudiante, preparar la tabla de reportes y mostrar los reportes
        private void PrepararTabla()
        {
            dgvRegistros.Columns.Clear();
            dgvRegistros.Rows.Clear();
            //configuramos el datagridview para que se vea mejor
            dgvRegistros.ReadOnly = true;
            dgvRegistros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRegistros.MultiSelect = false;
            dgvRegistros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRegistros.AllowUserToAddRows = false;
            //agregamos las columnas que necesitamos para mostrar la informacion
            dgvRegistros.Columns.Add("Id", "Id");
            dgvRegistros.Columns.Add("Codigo", "Código");
            dgvRegistros.Columns.Add("Nombre", "Estudiante");
            dgvRegistros.Columns.Add("Curso", "Curso");
            dgvRegistros.Columns.Add("Nota", "Nota");
            //la columna de id no se muestra, pero sirve para identificar cada registro y poder editarlo o eliminarlo
            dgvRegistros.Columns["Id"].Visible = false; 
        }
        //Llenamos la tabla con los datos que ya tenemos
        private void RefrescarTabla()
        {
            dgvRegistros.Rows.Clear();

            for (int i = 0; i < notas.Count; i++)
            {
                Notas n = notas[i];

                // buscar nombre del estudiante
                string nombreEst = "";
                Estudiantes est = estudiantes.FirstOrDefault(x =>
                    x.Codigo.Equals(n.Alumno, StringComparison.OrdinalIgnoreCase));
                //si el estudiante existe, obtenemos su nombre, sino dejamos el codigo del estudiante para mostrarlo
                if (est != null) nombreEst = est.Nombre;

                // buscar nombre del curso
                string nombreCurso = "";
                Cursos cur = cursos.FirstOrDefault(x => x.Codigo == n.Asignatura);
                //si el curso existe, obtenemos su nombre, sino dejamos el codigo del curso para mostrarlo
                if (cur != null) nombreCurso = cur.Nombre;
                // agregamos la fila a la tabla
                dgvRegistros.Rows.Add(n.Id, n.Alumno, nombreEst, nombreCurso, n.RNota);
            }
        }
        //Limpiams la casilla cuando ingresamos otros datos
        private void LimpiarCasillas()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtNota.Clear();
           
            
            if (cboCurso.Items.Count > 0)
                cboCurso.SelectedIndex = 0;
            //reiniciamos el id seleccionado para que no se edite o elimine un registro sin querer
            idSeleccionado = -1;  
            txtCodigo.Focus();     
        }

        //aqui actualizamos los reportes cada vez que se registra, edita o elimina
        //  una nota para que siempre se muestre la informacion actualizada
        private void ActualizarReportes()
        {
            //si no hay notas, mostramos los reportes con valores por defecto
            if (notas.Count == 0)
            {
                //si no hay notas, mostramos los reportes con valores por defecto
                lblPromedioGeneral.Text = "Promedio General: 0.00";
                lblNMayor.Text = "Nota Mayor: ";
                lblNMenor.Text = "Nota Menor: ";
                lblAprobados.Text = "Aprobados: (>60): 0";
                lblReprobados.Text = "Reprobados: (<=60): 0";
                return;
            }
            //calculamos el promedio general, la nota mayor, la nota menor, el numero de aprobados y reprobados
            double suma = 0;
            //inicializamos la nota mayor y menor con la primera nota para luego compararlas con las demas
            double mayor = notas[0].RNota;
            double menor = notas[0].RNota;
            //estas variables guardaran el codigo del estudiante y el curso de la nota mayor y menor para luego mostrar su nombre
            string CodigoMayor = notas[0].Alumno;
            string CodigoMenor = notas[0].Alumno;
            //estas variables guardaran el codigo del curso de la nota mayor y menor para luego mostrar su nombre
            string CursoMayor = notas[0].Asignatura;
            string CursoMenor = notas[0].Asignatura;
            //estas variables contaran el numero de aprobados y reprobados para mostrarlo en los reportes
            int aprobados = 0;
            int reprobados = 0;

            //recorremos la lista de notas para calcular el promedio,
            //  la nota mayor, la nota menor, el numero de aprobados y reprobados
            for (int i = 0; i < notas.Count; i++)
            {
                double n = notas[i].RNota;
                suma += n;
                if (n > mayor)
                {
                    //revisamos si la nota es mayor
                    mayor = n;
                    CodigoMayor = notas[i].Alumno;
                    CursoMayor = notas[i].Asignatura;
                }
                if (n < menor)
                {
                    //revisamos  si la nota es menor
                    menor = n;
                    CodigoMenor = notas[i].Alumno;
                    CursoMenor = notas[i].Asignatura;
                }

                //aqui damos el conteo de aprobados y reprobados
                if (n > 60)
                    aprobados++;
                else
                    reprobados++;
            }
            //proemdio general
            double promedio = suma / notas.Count;

            //buscamos el nombre del curso si es que existe
            string nombreMayor = estudiantes.FirstOrDefault(x =>
            x.Codigo.Equals(CodigoMayor, StringComparison.OrdinalIgnoreCase))?.Nombre ?? CodigoMayor;
            
            //buscamos el nombre del curso si es que existe para mostrarlo
            string nombreMenor = estudiantes.FirstOrDefault(x =>
            x.Codigo.Equals(CodigoMenor, StringComparison.OrdinalIgnoreCase))?.Nombre ?? CodigoMenor;

            //buscamos el nombre del curso si es que existe para mostrarlo
            string nombreCursoMayor = cursos.FirstOrDefault(x =>
            x.Codigo == CursoMayor)?.Nombre ?? CursoMayor;
            string nombreCursoMenor = cursos.FirstOrDefault(x =>
            x.Codigo == CursoMenor)?.Nombre ?? CursoMenor;

            //finalmente actualizo los labels de los reportes con la informacion calculada
            lblPromedioGeneral.Text = "Promedio General: " + promedio.ToString("0.00");
            lblNMayor.Text = "Nota Mayor: " + mayor.ToString("0.00") + " es " + nombreMayor + " " + "del curso "+nombreCursoMayor + "";
            lblNMenor.Text = "Nota Menor: " + menor.ToString("0.00") + " es " + nombreMenor + " " +"del curso "+ nombreCursoMenor + "";
            lblAprobados.Text = "Aprobados:" + aprobados;
            lblReprobados.Text = "Reprobados: " + reprobados;
        }
        //muestro en la tabla solo las notas que pertenecen al estuddiante buscado
        private void MostrarNotasDeEseEstudiante(string codigoEst)
        {
            dgvRegistros.Rows.Clear();

            for (int i = 0; i < notas.Count; i++)
            {
                Notas n = notas[i];
                //si la not no es del estudiante buscado, continuamos con la siguiente iteracion
                if (!n.Alumno.Equals(codigoEst, StringComparison.OrdinalIgnoreCase))
                    continue;
                //buscamos el nombre del estudiante para mostrarlo en la tabla
                string nombreEst = "";
                var est = estudiantes.FirstOrDefault(x => x.Codigo.Equals(n.Alumno, StringComparison.OrdinalIgnoreCase));
                if (est != null) nombreEst = est.Nombre;
                //buscamos el nombre del curso para mostrarlo en la tabla
                string nombreCurso = "";
                var cur = cursos.FirstOrDefault(x => x.Codigo == n.Asignatura);
                if (cur != null) nombreCurso = cur.Nombre;
                //agregamos la fila filtrada a la tabla
                dgvRegistros.Rows.Add(n.Id, n.Alumno, nombreEst, nombreCurso, n.RNota);
            }
        }

        //dejo la lista la tabla de reportes 
        private void RReportes()
        {
            dgvReportes.Columns.Clear();
            dgvReportes.Rows.Clear();

            dgvReportes.ReadOnly = true; 
            dgvReportes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReportes.MultiSelect = false;
            dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportes.AllowUserToAddRows = false;

            dgvReportes.Columns.Add("Codigo", "Codigo");
            dgvReportes.Columns.Add("Nombre", "Nombre");
            dgvReportes.Columns.Add("Curso", "Curso");
            dgvReportes.Columns.Add("Nota", "Nota");
            dgvReportes.Columns.Add("Estado", "Estado");
        }

        //llenamos la tabla de reportes con la informacion de las notas,
        //el nombre del estudiante, el nombre del curso y el estado de aprobado o reprobado
        private void Reportes()
        {
            dgvReportes.Rows.Clear();
            for (int i = 0; i < notas.Count; i++)
            {
                Notas n= notas[i];
                // Nombre del estudiante
                string nombreEst = "";
                var est = estudiantes.FirstOrDefault(x => 
                x.Codigo.Equals(n.Alumno, StringComparison.OrdinalIgnoreCase));
                if (est != null) nombreEst = est.Nombre;

                //nombre del curso
                string nombreCurso = "";
                var cur = cursos.FirstOrDefault(x =>
                x.Codigo == n.Asignatura);
                if (cur != null) nombreCurso = cur.Nombre;

                //estado de aprobado o reprobado
                string estado = (n.RNota > 60) ? "Aprobado" : "Reprobado";
                dgvReportes.Rows.Add(n.Alumno, nombreEst, nombreCurso, n.RNota.ToString("0.00"), estado);

            }
        }

        //en este punto ejecutamos el formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            //agregamos algunos cursos por defecto para que el usuario pueda seleccionar al registrar una nota
            cursos.Add(new Cursos("mate","Matematica"));
            cursos.Add(new Cursos("quim", "Quimica"));
            cursos.Add(new Cursos("prog", "Programacion"));
            //cursos base para probar el programa
            cboCurso.DataSource = null;
            cboCurso.DataSource = cursos;
            
            //preparamos la tabla para mostrar los registros de notas
            PrepararTabla();
            RefrescarTabla();
            ActualizarReportes();
            RReportes();
            //Reportes();

        }
       
        //boton reggistrar, agrega y actualiza informacion
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            //obtenemos los datos ingresados por el usuario  
            string codigo = txtCodigo.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            //validamos que se haya seleccionado un curso, que el codigo y nombre no esten vacios, que la nota sea un numero y que este entre 0 y 100
            if (cboCurso.SelectedItem==null)
            {
                MessageBox.Show("Selecciona un curso");
                return;
            }
            string codCurso=(cboCurso.SelectedItem as  Cursos).Codigo;

            //validacion de datos
            if(codigo==""||nombre=="")
            {
                MessageBox.Show("Falta codigo o nombre");
                return;
            }
            //
            if (!double.TryParse(txtNota.Text.Trim(), out double nota))
            {
                MessageBox.Show("La nota tiene que ser un numero");
                return;  
            }
            if (nota < 0 || nota > 100)
            {
                MessageBox.Show("La nota no puede ser menor a 0 ni superior a 100");
                return;
            }

            //si el estudiante no existe, lo agrego
            Estudiantes est=estudiantes.FirstOrDefault(x => x.Codigo.Equals(codigo,StringComparison.OrdinalIgnoreCase));
            if(est==null)
            
                estudiantes.Add(new Estudiantes(codigo,nombre));
            
            else
            
                est.Nombre = nombre;
            
            //evitams la duplicacion del mismo estudiante
            //en dado caso actualizo
            Notas reg=notas.FirstOrDefault(x => 
            x.Alumno.Equals(codigo, StringComparison.OrdinalIgnoreCase) &&
            x.Asignatura.Equals(codCurso, StringComparison.OrdinalIgnoreCase));
            
            if(reg==null)
            
                notas.Add(new Notas(nextId++, codigo,codCurso, nota));
            
            else
            
                reg.RNota = nota;//actualizo la nota del estudiante
            RefrescarTabla();
            ActualizarReportes();
            
        }

        private void dgvRegistros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        { 
        }
        //cuando el usuario hace click en una fila de la tabla, se cargan los datos de esa fila en las casillas para que pueda editarlos o eliminarlos
        private void dgvRegistros_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            //obtengo el DI oculto de fila seleccionada
            idSeleccionado = Convert.ToInt32(dgvRegistros.Rows[e.RowIndex].Cells["Id"].Value);

            var reg = notas.FirstOrDefault(x => x.Id == idSeleccionado);
            if (reg == null) return;
            //lleno los espacios con datos
            txtCodigo.Text = reg.Alumno;

            var est = estudiantes.FirstOrDefault(x =>
                x.Codigo.Equals(reg.Alumno, StringComparison.OrdinalIgnoreCase));
            txtNombre.Text = (est != null) ? est.Nombre : "";

            var curso = cursos.FirstOrDefault(x => x.Codigo == reg.Asignatura);
            if (curso != null) cboCurso.SelectedItem = curso;

            txtNota.Text = reg.RNota.ToString();
            //por si quiero que los reportes cmabien al seleccionar
            ActualizarReportes();
        }

        //boton editar: modificamos el registro seleccionado con los datos ingresados en las casillas, si no se ha seleccionado ningun registro, se muestra un mensaje de error
        private void btnEditar_Click(object sender, EventArgs e)
        {
            
            if(idSeleccionado==-1)
            {
            MessageBox.Show("Selecciona un registro para editar");
                return;
            }//validacion de datos
            if (!double.TryParse(txtNota.Text.Trim(), out double nota))
            {
                MessageBox.Show("La nota tiene que ser un numero");
                return;
            }//validacion de nota
            if (nota < 0 || nota > 100)
            {
                MessageBox.Show("La nota no puede ser menor a 0 ni superior a 100");
                return;
            }//buscamos el registro de nota seleccionado para editarlo
            var reg = notas.FirstOrDefault(x => x.Id == idSeleccionado);
            if (reg == null) return;

            //actualizar nombre del estudiante
            var est = estudiantes.FirstOrDefault(x =>
                x.Codigo.Equals(reg.Alumno, StringComparison.OrdinalIgnoreCase));
            if (est != null) 
                est.Nombre = (txtNombre.Text.Trim());

            //actualizar curso
            Cursos cursoSel = (Cursos)cboCurso.SelectedItem;
            reg.Asignatura = cursoSel.Codigo;

            //actualizar nota
            reg.RNota = nota;

           RefrescarTabla();
            ActualizarReportes();
            Reportes();

        }

        private void button1_Click(object sender, EventArgs e)
        {

            LimpiarCasillas();
        }

        //boton eliminar: borramos el registro seleccionado
        private void btnEliminar_Click(object sender, EventArgs e)
        {   
            if(idSeleccionado == -1)
            {
                MessageBox.Show("Selecciona un registro para eliminar");
                return;
            }
            var reg = notas.FirstOrDefault(x => x.Id == idSeleccionado);   
            if (reg == null) return;
            notas.Remove(reg);
            RefrescarTabla();
             LimpiarCasillas();
            ActualizarReportes();
        }

        //boton buscar: buscamos por codigo y por nombre, si se encuentra el estudiante,
        //se muestran solo sus notas en la tabla, si no se encuentra, se muestra un mensaje de error
        private void btnBuscar_Click(object sender, EventArgs e)
        {   
            
            string cod = txtBuscarCodigo.Text.Trim();
            string nom = txtBuscarNombre.Text.Trim();

            if (cod == "" && nom == "")
            {
                MessageBox.Show("Escribe un código o un nombre para buscar.");
                return;
            }

            int pos = -1;

            // Búsqueda secuencial: recorremos la  lista para encntrar al estudiante que coincida
            for (int i = 0; i < estudiantes.Count; i++)
            {
                bool coincideCodigo = true;
                bool coincideNombre = true;
                
                if (cod != "")
                    coincideCodigo = estudiantes[i].Codigo.Equals(cod, StringComparison.OrdinalIgnoreCase);
                //si el codigo no es vacio, revisamos si coincide con el codigo del estudiante, si el codigo es vacio,
                //lo consideramos como una coincidencia para que se pueda buscar solo por nombre
                if (nom != "")
                    coincideNombre = estudiantes[i].Nombre.ToLower().Contains(nom.ToLower());

                if (coincideCodigo && coincideNombre)
                {
                    pos = i;
                    break;
                }
            }

            if (pos == -1)
            {
                MessageBox.Show("No se encontró ningún estudiante con esos datos.");
                return;
            }

            // Mostrar el estudiante encontrado
            txtCodigo.Text = estudiantes[pos].Codigo;
            txtNombre.Text = estudiantes[pos].Nombre;

            // Mostrar solo sus notas en la tabla
            MostrarNotasDeEseEstudiante(estudiantes[pos].Codigo);
        }

        private void lblEstudiante_Click(object sender, EventArgs e)
        {

        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            Reportes();
        }

        //boton mostrar todo: muestra todas las notas en la tabla, es decir
        //quita el filtro de busqueda y muestra toda la informacion
        private void btnMostrar_Click(object sender, EventArgs e)
        {
           RefrescarTabla();
            LimpiarCasillas();
        }
    }
}