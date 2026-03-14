using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Lab02_Ej4_Biblioteca.Models;

namespace Lab02_Ej4_Biblioteca
{
    public partial class FrmBiblioteca : Form
    {
        // Almacenamiento en memoria (estructuras dinámicas)
        private readonly List<Libro> _libros = new List<Libro>();
        private readonly List<Usuario> _usuarios = new List<Usuario>();
        private readonly List<Prestamo> _prestamos = new List<Prestamo>();

        // BindingSource para evitar errores internos del CurrencyManager en dgvPrestamos
        private readonly BindingSource _bsPrestamos = new BindingSource();

        // Consecutivo para préstamos
        private int _nextPrestamoId = 1;

        public FrmBiblioteca()
        {
            InitializeComponent();
        }

        // Inicialización general del formulario
        private void FrmBiblioteca_Load(object sender, EventArgs e)
        {
            ConfigurarGrids();
            CargarDatosDemo();

            RefrescarLibros();
            RefrescarUsuarios();
            RefrescarCombosPrestamo();

            // Enlace estable del grid de préstamos (se asigna una sola vez)
            _bsPrestamos.DataSource = _prestamos;
            dgvPrestamos.DataSource = _bsPrestamos;

            // Deshabilita sorting por encabezados para evitar lógica interna innecesaria
            for (int i = 0; i < dgvPrestamos.Columns.Count; i++)
                dgvPrestamos.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;

            RefrescarPrestamos();
            ActualizarReportes();
            tabControl1.SelectedTab = tabInicio;

        }
        private void btnIrLibros_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabLibros;
        }

        private void btnIrUsuarios_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabUsuarios;
        }

        private void btnIrPrestamos_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPrestamos;
        }

        private void btnIrReportes_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabReportes;
        }

        // Configuración visual/funcional de los DataGridView
        private void ConfigurarGrids()
        {
            dgvLibros.AutoGenerateColumns = true;
            dgvUsuarios.AutoGenerateColumns = true;
            dgvPrestamos.AutoGenerateColumns = true;
            dgvTop5.AutoGenerateColumns = true;

            dgvLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrestamos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvLibros.MultiSelect = false;
            dgvUsuarios.MultiSelect = false;
            dgvPrestamos.MultiSelect = false;

            dgvLibros.ReadOnly = true;
            dgvUsuarios.ReadOnly = true;
            dgvPrestamos.ReadOnly = true;
            dgvTop5.ReadOnly = true;

            dgvPrestamos.AllowUserToAddRows = false;
            dgvPrestamos.AllowUserToDeleteRows = false;

            // Ajuste Fill para que no se reduzcan columnas al refrescar
            dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrestamos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTop5.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvLibros.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvUsuarios.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvPrestamos.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvTop5.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        }

        // Datos de prueba para demostración
        private void CargarDatosDemo()
        {
            if (_libros.Count > 0 || _usuarios.Count > 0) return;

            _libros.Add(new Libro("L001", "Cien años de soledad", "Gabriel García Márquez"));
            _libros.Add(new Libro("L002", "El principito", "Antoine de Saint-Exupéry"));
            _libros.Add(new Libro("L003", "La Odisea", "Homero"));
            _libros.Add(new Libro("L004", "Don Quijote", "Miguel de Cervantes"));
            _libros.Add(new Libro("L005", "La metamorfosis", "Franz Kafka"));
            _libros.Add(new Libro("L006", "Rayuela", "Julio Cortázar"));

            _usuarios.Add(new Usuario("U001", "Ana López"));
            _usuarios.Add(new Usuario("U002", "Luis Pérez"));
            _usuarios.Add(new Usuario("U003", "María Gómez"));
        }

        // Refresca el grid de libros
        private void RefrescarLibros(List<Libro> fuente = null)
        {
            dgvLibros.DataSource = null;
            dgvLibros.DataSource = fuente ?? _libros;

            AjustarColumnasLibros();
        }

        // Refresca el grid de usuarios
        private void RefrescarUsuarios(List<Usuario> fuente = null)
        {
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = fuente ?? _usuarios;

            AjustarColumnasUsuarios();
        }

        // Refresca el grid de préstamos SIN reasignar el DataSource
        private void RefrescarPrestamos()
        {
            _bsPrestamos.ResetBindings(false);

            // Asegura una celda actual válida para evitar estados inconsistentes
            if (dgvPrestamos.Rows.Count > 0 && dgvPrestamos.Columns.Count > 0)
            {
                if (dgvPrestamos.CurrentCell == null)
                    dgvPrestamos.CurrentCell = dgvPrestamos.Rows[0].Cells[0];

                dgvPrestamos.ClearSelection();
            }
        }

        // Refresca los combos: usuarios (todos) y libros (solo disponibles)
        private void RefrescarCombosPrestamo()
        {
            cmbPrestamoUsuario.DataSource = null;
            cmbPrestamoUsuario.DataSource = _usuarios;

            List<Libro> disponibles = new List<Libro>();
            for (int i = 0; i < _libros.Count; i++)
            {
                if (_libros[i].Disponible)
                    disponibles.Add(_libros[i]);
            }

            cmbPrestamoLibro.DataSource = null;
            cmbPrestamoLibro.DataSource = disponibles;
        }

        // Ajuste de anchos relativos para libros (FillWeight)
        private void AjustarColumnasLibros()
        {
            if (dgvLibros.Columns.Count == 0) return;

            dgvLibros.Columns["Codigo"].FillWeight = 12;
            dgvLibros.Columns["Titulo"].FillWeight = 30;
            dgvLibros.Columns["Autor"].FillWeight = 35;
            dgvLibros.Columns["Disponible"].FillWeight = 10;
            dgvLibros.Columns["VecesPrestado"].FillWeight = 13;
        }

        // Ajuste de anchos relativos para usuarios
        private void AjustarColumnasUsuarios()
        {
            if (dgvUsuarios.Columns.Count == 0) return;

            dgvUsuarios.Columns["Codigo"].FillWeight = 20;
            dgvUsuarios.Columns["Nombre"].FillWeight = 80;
        }

        // Evento: clic en libro (carga datos en TextBox)
        private void dgvLibros_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvLibros.Rows[e.RowIndex];

            txtLibroCodigo.Text = fila.Cells["Codigo"].Value?.ToString();
            txtLibroTitulo.Text = fila.Cells["Titulo"].Value?.ToString();
            txtLibroAutor.Text = fila.Cells["Autor"].Value?.ToString();
        }

        // Evento: clic en usuario (carga datos en TextBox)
        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];

            txtUsuarioCodigo.Text = fila.Cells["Codigo"].Value?.ToString();
            txtUsuarioNombre.Text = fila.Cells["Nombre"].Value?.ToString();
        }

        // Búsqueda secuencial de libro
        private Libro BuscarLibroPorCodigo(string codigo)
        {
            for (int i = 0; i < _libros.Count; i++)
            {
                if (string.Equals(_libros[i].Codigo, codigo, StringComparison.OrdinalIgnoreCase))
                    return _libros[i];
            }
            return null;
        }

        // Búsqueda secuencial de usuario
        private Usuario BuscarUsuarioPorCodigo(string codigo)
        {
            for (int i = 0; i < _usuarios.Count; i++)
            {
                if (string.Equals(_usuarios[i].Codigo, codigo, StringComparison.OrdinalIgnoreCase))
                    return _usuarios[i];
            }
            return null;
        }

        // Búsqueda de préstamo activo por código de libro
        private Prestamo BuscarPrestamoActivoPorCodigoLibro(string codigoLibro)
        {
            for (int i = 0; i < _prestamos.Count; i++)
            {
                if (_prestamos[i].Activo &&
                    string.Equals(_prestamos[i].CodigoLibro, codigoLibro, StringComparison.OrdinalIgnoreCase))
                    return _prestamos[i];
            }
            return null;
        }

        // =========================
        // CRUD LIBROS
        // =========================
        private void btnLibroAgregar_Click(object sender, EventArgs e)
        {
            string codigo = txtLibroCodigo.Text.Trim();
            string titulo = txtLibroTitulo.Text.Trim();
            string autor = txtLibroAutor.Text.Trim();

            if (codigo == "" || titulo == "" || autor == "")
            {
                MessageBox.Show("Complete Código, Título y Autor.");
                return;
            }

            if (BuscarLibroPorCodigo(codigo) != null)
            {
                MessageBox.Show("Ya existe un libro con ese código.");
                return;
            }

            _libros.Add(new Libro(codigo, titulo, autor));

            RefrescarLibros();
            RefrescarCombosPrestamo();
            LimpiarLibro();
            ActualizarReportes();
        }

        private void btnLibroEditar_Click(object sender, EventArgs e)
        {
            string codigo = txtLibroCodigo.Text.Trim();
            if (codigo == "")
            {
                MessageBox.Show("Ingrese el código del libro a editar.");
                return;
            }

            Libro libro = BuscarLibroPorCodigo(codigo);
            if (libro == null)
            {
                MessageBox.Show("No se encontró el libro.");
                return;
            }

            string titulo = txtLibroTitulo.Text.Trim();
            string autor = txtLibroAutor.Text.Trim();

            if (titulo == "" || autor == "")
            {
                MessageBox.Show("Título y Autor no pueden ir vacíos.");
                return;
            }

            libro.Titulo = titulo;
            libro.Autor = autor;

            RefrescarLibros();
            RefrescarCombosPrestamo();
            ActualizarReportes();
        }

        private void btnLibroEliminar_Click(object sender, EventArgs e)
        {
            string codigo = txtLibroCodigo.Text.Trim();
            if (codigo == "")
            {
                MessageBox.Show("Ingrese el código del libro a eliminar.");
                return;
            }

            Libro libro = BuscarLibroPorCodigo(codigo);
            if (libro == null)
            {
                MessageBox.Show("No se encontró el libro.");
                return;
            }

            if (!libro.Disponible)
            {
                MessageBox.Show("No se puede eliminar: el libro está prestado.");
                return;
            }

            _libros.Remove(libro);

            RefrescarLibros();
            RefrescarCombosPrestamo();
            LimpiarLibro();
            ActualizarReportes();
        }

        private void btnLibroLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarLibro();
        }

        private void LimpiarLibro()
        {
            txtLibroCodigo.Clear();
            txtLibroTitulo.Clear();
            txtLibroAutor.Clear();
            txtLibroCodigo.Focus();
        }

        private void btnLibroBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtLibroBuscar.Text.Trim();

            if (texto == "")
            {
                RefrescarLibros();
                return;
            }

            Libro porCodigo = BuscarLibroPorCodigo(texto);
            if (porCodigo != null)
            {
                RefrescarLibros(new List<Libro> { porCodigo });
                return;
            }

            List<Libro> filtrados = new List<Libro>();
            for (int i = 0; i < _libros.Count; i++)
            {
                string t = _libros[i].Titulo ?? "";
                string a = _libros[i].Autor ?? "";

                if (t.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    a.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    filtrados.Add(_libros[i]);
                }
            }

            RefrescarLibros(filtrados);
        }

        // =========================
        // CRUD USUARIOS
        // =========================
        private void btnUsuarioAgregar_Click(object sender, EventArgs e)
        {
            string codigo = txtUsuarioCodigo.Text.Trim();
            string nombre = txtUsuarioNombre.Text.Trim();

            if (codigo == "" || nombre == "")
            {
                MessageBox.Show("Complete Código y Nombre.");
                return;
            }

            if (BuscarUsuarioPorCodigo(codigo) != null)
            {
                MessageBox.Show("Ya existe un usuario con ese código.");
                return;
            }

            _usuarios.Add(new Usuario(codigo, nombre));

            RefrescarUsuarios();
            RefrescarCombosPrestamo();
            LimpiarUsuario();
        }

        private void btnUsuarioEditar_Click(object sender, EventArgs e)
        {
            string codigo = txtUsuarioCodigo.Text.Trim();
            if (codigo == "")
            {
                MessageBox.Show("Ingrese el código del usuario a editar.");
                return;
            }

            Usuario u = BuscarUsuarioPorCodigo(codigo);
            if (u == null)
            {
                MessageBox.Show("No se encontró el usuario.");
                return;
            }

            string nombre = txtUsuarioNombre.Text.Trim();
            if (nombre == "")
            {
                MessageBox.Show("El nombre no puede ir vacío.");
                return;
            }

            u.Nombre = nombre;

            RefrescarUsuarios();
            RefrescarCombosPrestamo();
        }

        private void btnUsuarioEliminar_Click(object sender, EventArgs e)
        {
            string codigo = txtUsuarioCodigo.Text.Trim();
            if (codigo == "")
            {
                MessageBox.Show("Ingrese el código del usuario a eliminar.");
                return;
            }

            Usuario u = BuscarUsuarioPorCodigo(codigo);
            if (u == null)
            {
                MessageBox.Show("No se encontró el usuario.");
                return;
            }

            for (int i = 0; i < _prestamos.Count; i++)
            {
                if (_prestamos[i].Activo &&
                    string.Equals(_prestamos[i].CodigoUsuario, codigo, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("No se puede eliminar: el usuario tiene préstamos activos.");
                    return;
                }
            }

            _usuarios.Remove(u);

            RefrescarUsuarios();
            RefrescarCombosPrestamo();
            LimpiarUsuario();
        }

        private void btnUsuarioLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarUsuario();
        }

        private void LimpiarUsuario()
        {
            txtUsuarioCodigo.Clear();
            txtUsuarioNombre.Clear();
            txtUsuarioCodigo.Focus();
        }

        private void btnUsuarioBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtUsuarioBuscar.Text.Trim();

            if (texto == "")
            {
                RefrescarUsuarios();
                return;
            }

            Usuario porCodigo = BuscarUsuarioPorCodigo(texto);
            if (porCodigo != null)
            {
                RefrescarUsuarios(new List<Usuario> { porCodigo });
                return;
            }

            List<Usuario> filtrados = new List<Usuario>();
            for (int i = 0; i < _usuarios.Count; i++)
            {
                string n = _usuarios[i].Nombre ?? "";
                if (n.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0)
                    filtrados.Add(_usuarios[i]);
            }

            RefrescarUsuarios(filtrados);
        }

        // =========================
        // PRÉSTAMOS Y DEVOLUCIONES
        // =========================
        private void btnPrestar_Click(object sender, EventArgs e)
        {
            if (cmbPrestamoUsuario.SelectedItem == null)
            {
                MessageBox.Show("No hay usuarios registrados o no se ha seleccionado uno.");
                return;
            }

            if (cmbPrestamoLibro.SelectedItem == null)
            {
                MessageBox.Show("No hay libros disponibles para préstamo.");
                return;
            }

            Usuario usuario = (Usuario)cmbPrestamoUsuario.SelectedItem;
            Libro libro = (Libro)cmbPrestamoLibro.SelectedItem;

            if (!libro.Disponible)
            {
                MessageBox.Show("El libro ya está prestado.");
                return;
            }

            Prestamo p = new Prestamo
            {
                Id = _nextPrestamoId++,
                CodigoLibro = libro.Codigo,
                CodigoUsuario = usuario.Codigo,
                FechaPrestamo = DateTime.Now,
                FechaDevolucion = null,
                Activo = true
            };

            _prestamos.Add(p);

            libro.Disponible = false;
            libro.VecesPrestado++;

            RefrescarPrestamos();
            RefrescarLibros();
            RefrescarCombosPrestamo();
            ActualizarReportes();

            MessageBox.Show($"Préstamo registrado. ID: {p.Id}");
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            string txt = txtDevolver.Text.Trim();
            if (txt == "")
            {
                MessageBox.Show("Escriba el ID del préstamo o el código del libro.");
                return;
            }

            Prestamo prestamo = null;

            if (int.TryParse(txt, out int id))
            {
                for (int i = 0; i < _prestamos.Count; i++)
                {
                    if (_prestamos[i].Id == id && _prestamos[i].Activo)
                    {
                        prestamo = _prestamos[i];
                        break;
                    }
                }
            }
            else
            {
                prestamo = BuscarPrestamoActivoPorCodigoLibro(txt);
            }

            if (prestamo == null)
            {
                MessageBox.Show("No se encontró un préstamo activo con ese dato.");
                return;
            }

            prestamo.Activo = false;
            prestamo.FechaDevolucion = DateTime.Now;

            Libro libro = BuscarLibroPorCodigo(prestamo.CodigoLibro);
            if (libro != null)
                libro.Disponible = true;

            RefrescarPrestamos();
            RefrescarLibros();
            RefrescarCombosPrestamo();
            ActualizarReportes();

            MessageBox.Show("Devolución registrada correctamente.");
        }

        // =========================
        // REPORTES
        // =========================
        private void btnActualizarReportes_Click(object sender, EventArgs e)
        {
            ActualizarReportes();
        }

        private void ActualizarReportes()
        {
            int disponibles = 0;
            int prestados = 0;

            for (int i = 0; i < _libros.Count; i++)
            {
                if (_libros[i].Disponible) disponibles++;
                else prestados++;
            }

            lblDisponibles.Text = $"Disponibles: {disponibles}";
            lblPrestados.Text = $"Prestados: {prestados}";

            if (_libros.Count == 0)
            {
                lblMasPrestado.Text = "Más prestado: (sin libros)";
                lblMenosPrestado.Text = "Menos prestado: (sin libros)";
                dgvTop5.DataSource = null;
                return;
            }

            Libro mas = _libros[0];
            Libro menos = _libros[0];

            for (int i = 1; i < _libros.Count; i++)
            {
                if (_libros[i].VecesPrestado > mas.VecesPrestado) mas = _libros[i];
                if (_libros[i].VecesPrestado < menos.VecesPrestado) menos = _libros[i];
            }

            lblMasPrestado.Text = $"Más prestado: {mas.Codigo} - {mas.Titulo} ({mas.VecesPrestado})";
            lblMenosPrestado.Text = $"Menos prestado: {menos.Codigo} - {menos.Titulo} ({menos.VecesPrestado})";

            List<Libro> copia = new List<Libro>();
            for (int i = 0; i < _libros.Count; i++) copia.Add(_libros[i]);

            for (int i = 0; i < copia.Count - 1; i++)
            {
                for (int j = 0; j < copia.Count - 1 - i; j++)
                {
                    if (copia[j].VecesPrestado < copia[j + 1].VecesPrestado)
                    {
                        Libro temp = copia[j];
                        copia[j] = copia[j + 1];
                        copia[j + 1] = temp;
                    }
                }
            }

            List<Libro> top5 = new List<Libro>();
            int limite = copia.Count < 5 ? copia.Count : 5;
            for (int i = 0; i < limite; i++) top5.Add(copia[i]);

            dgvTop5.DataSource = null;
            dgvTop5.DataSource = top5;
        }
        private void label10_Click(object sender, EventArgs e)
        {
            // Evento requerido por el diseñador; no se usa lógica aquí.
        }

        private void label5_Click(object sender, EventArgs e)
        {
            // Evento requerido por el diseñador; no se usa lógica aquí.
        }
    }
}