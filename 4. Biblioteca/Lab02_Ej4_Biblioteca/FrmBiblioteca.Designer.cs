namespace Lab02_Ej4_Biblioteca
{
    partial class FrmBiblioteca
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmBiblioteca));
            this.label1 = new System.Windows.Forms.Label();
            this.tabReportes = new System.Windows.Forms.TabPage();
            this.lblDisponibles = new System.Windows.Forms.Label();
            this.lblPrestados = new System.Windows.Forms.Label();
            this.lblMasPrestado = new System.Windows.Forms.Label();
            this.lblMenosPrestado = new System.Windows.Forms.Label();
            this.dgvTop5 = new System.Windows.Forms.DataGridView();
            this.btnActualizarReportes = new System.Windows.Forms.Button();
            this.tabPrestamos = new System.Windows.Forms.TabPage();
            this.cmbPrestamoUsuario = new System.Windows.Forms.ComboBox();
            this.cmbPrestamoLibro = new System.Windows.Forms.ComboBox();
            this.btnPrestar = new System.Windows.Forms.Button();
            this.btnDevolver = new System.Windows.Forms.Button();
            this.txtDevolver = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dgvPrestamos = new System.Windows.Forms.DataGridView();
            this.tabUsuarios = new System.Windows.Forms.TabPage();
            this.txtUsuarioCodigo = new System.Windows.Forms.TextBox();
            this.txtUsuarioNombre = new System.Windows.Forms.TextBox();
            this.txtUsuarioBuscar = new System.Windows.Forms.TextBox();
            this.btnUsuarioAgregar = new System.Windows.Forms.Button();
            this.btnUsuarioEditar = new System.Windows.Forms.Button();
            this.btnUsuarioEliminar = new System.Windows.Forms.Button();
            this.btnUsuarioLimpiar = new System.Windows.Forms.Button();
            this.btnUsuarioBuscar = new System.Windows.Forms.Button();
            this.dgvUsuarios = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tabLibros = new System.Windows.Forms.TabPage();
            this.txtLibroCodigo = new System.Windows.Forms.TextBox();
            this.txtLibroTitulo = new System.Windows.Forms.TextBox();
            this.txtLibroAutor = new System.Windows.Forms.TextBox();
            this.txtLibroBuscar = new System.Windows.Forms.TextBox();
            this.btnLibroAgregar = new System.Windows.Forms.Button();
            this.btnLibroEditar = new System.Windows.Forms.Button();
            this.btnLibroEliminar = new System.Windows.Forms.Button();
            this.btnLibroLimpiar = new System.Windows.Forms.Button();
            this.btnLibroBuscar = new System.Windows.Forms.Button();
            this.dgvLibros = new System.Windows.Forms.DataGridView();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabInicio = new System.Windows.Forms.TabPage();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.btnIrLibros = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.btnIrUsuarios = new System.Windows.Forms.Button();
            this.btnIrPrestamos = new System.Windows.Forms.Button();
            this.btnIrReportes = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.tabReportes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTop5)).BeginInit();
            this.tabPrestamos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).BeginInit();
            this.tabUsuarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            this.tabLibros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabInicio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1023, 708);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 13);
            this.label1.TabIndex = 1;
            // 
            // tabReportes
            // 
            this.tabReportes.BackColor = System.Drawing.Color.Linen;
            this.tabReportes.Controls.Add(this.btnActualizarReportes);
            this.tabReportes.Controls.Add(this.dgvTop5);
            this.tabReportes.Controls.Add(this.lblMenosPrestado);
            this.tabReportes.Controls.Add(this.lblMasPrestado);
            this.tabReportes.Controls.Add(this.lblPrestados);
            this.tabReportes.Controls.Add(this.lblDisponibles);
            this.tabReportes.Location = new System.Drawing.Point(4, 41);
            this.tabReportes.Name = "tabReportes";
            this.tabReportes.Padding = new System.Windows.Forms.Padding(3);
            this.tabReportes.Size = new System.Drawing.Size(1479, 747);
            this.tabReportes.TabIndex = 3;
            this.tabReportes.Text = "Reportes";
            // 
            // lblDisponibles
            // 
            this.lblDisponibles.AutoSize = true;
            this.lblDisponibles.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisponibles.Location = new System.Drawing.Point(206, 466);
            this.lblDisponibles.Name = "lblDisponibles";
            this.lblDisponibles.Size = new System.Drawing.Size(78, 32);
            this.lblDisponibles.TabIndex = 0;
            this.lblDisponibles.Text = "label2";
            // 
            // lblPrestados
            // 
            this.lblPrestados.AutoSize = true;
            this.lblPrestados.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold);
            this.lblPrestados.Location = new System.Drawing.Point(206, 537);
            this.lblPrestados.Name = "lblPrestados";
            this.lblPrestados.Size = new System.Drawing.Size(78, 32);
            this.lblPrestados.TabIndex = 1;
            this.lblPrestados.Text = "label2";
            // 
            // lblMasPrestado
            // 
            this.lblMasPrestado.AutoSize = true;
            this.lblMasPrestado.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold);
            this.lblMasPrestado.Location = new System.Drawing.Point(206, 608);
            this.lblMasPrestado.Name = "lblMasPrestado";
            this.lblMasPrestado.Size = new System.Drawing.Size(78, 32);
            this.lblMasPrestado.TabIndex = 2;
            this.lblMasPrestado.Text = "label2";
            // 
            // lblMenosPrestado
            // 
            this.lblMenosPrestado.AutoSize = true;
            this.lblMenosPrestado.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold);
            this.lblMenosPrestado.Location = new System.Drawing.Point(206, 677);
            this.lblMenosPrestado.Name = "lblMenosPrestado";
            this.lblMenosPrestado.Size = new System.Drawing.Size(78, 32);
            this.lblMenosPrestado.TabIndex = 3;
            this.lblMenosPrestado.Text = "label2";
            // 
            // dgvTop5
            // 
            this.dgvTop5.BackgroundColor = System.Drawing.SystemColors.Info;
            this.dgvTop5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTop5.Location = new System.Drawing.Point(170, 71);
            this.dgvTop5.Name = "dgvTop5";
            this.dgvTop5.Size = new System.Drawing.Size(1198, 314);
            this.dgvTop5.TabIndex = 4;
            // 
            // btnActualizarReportes
            // 
            this.btnActualizarReportes.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnActualizarReportes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizarReportes.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold);
            this.btnActualizarReportes.Location = new System.Drawing.Point(1036, 510);
            this.btnActualizarReportes.Name = "btnActualizarReportes";
            this.btnActualizarReportes.Size = new System.Drawing.Size(199, 87);
            this.btnActualizarReportes.TabIndex = 5;
            this.btnActualizarReportes.Text = "ACTUALIZAR REPORTE";
            this.btnActualizarReportes.UseVisualStyleBackColor = false;
            this.btnActualizarReportes.Click += new System.EventHandler(this.btnActualizarReportes_Click);
            // 
            // tabPrestamos
            // 
            this.tabPrestamos.BackColor = System.Drawing.Color.AntiqueWhite;
            this.tabPrestamos.Controls.Add(this.dgvPrestamos);
            this.tabPrestamos.Controls.Add(this.label7);
            this.tabPrestamos.Controls.Add(this.label6);
            this.tabPrestamos.Controls.Add(this.label5);
            this.tabPrestamos.Controls.Add(this.txtDevolver);
            this.tabPrestamos.Controls.Add(this.btnDevolver);
            this.tabPrestamos.Controls.Add(this.btnPrestar);
            this.tabPrestamos.Controls.Add(this.cmbPrestamoLibro);
            this.tabPrestamos.Controls.Add(this.cmbPrestamoUsuario);
            this.tabPrestamos.Location = new System.Drawing.Point(4, 41);
            this.tabPrestamos.Name = "tabPrestamos";
            this.tabPrestamos.Padding = new System.Windows.Forms.Padding(3);
            this.tabPrestamos.Size = new System.Drawing.Size(1479, 747);
            this.tabPrestamos.TabIndex = 2;
            this.tabPrestamos.Text = "Préstamos";
            // 
            // cmbPrestamoUsuario
            // 
            this.cmbPrestamoUsuario.FormattingEnabled = true;
            this.cmbPrestamoUsuario.Location = new System.Drawing.Point(80, 123);
            this.cmbPrestamoUsuario.Name = "cmbPrestamoUsuario";
            this.cmbPrestamoUsuario.Size = new System.Drawing.Size(294, 40);
            this.cmbPrestamoUsuario.TabIndex = 0;
            // 
            // cmbPrestamoLibro
            // 
            this.cmbPrestamoLibro.FormattingEnabled = true;
            this.cmbPrestamoLibro.Location = new System.Drawing.Point(466, 123);
            this.cmbPrestamoLibro.Name = "cmbPrestamoLibro";
            this.cmbPrestamoLibro.Size = new System.Drawing.Size(423, 40);
            this.cmbPrestamoLibro.TabIndex = 1;
            // 
            // btnPrestar
            // 
            this.btnPrestar.BackColor = System.Drawing.Color.Yellow;
            this.btnPrestar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrestar.Location = new System.Drawing.Point(326, 364);
            this.btnPrestar.Name = "btnPrestar";
            this.btnPrestar.Size = new System.Drawing.Size(172, 55);
            this.btnPrestar.TabIndex = 2;
            this.btnPrestar.Text = "PRESTAR";
            this.btnPrestar.UseVisualStyleBackColor = false;
            this.btnPrestar.Click += new System.EventHandler(this.btnPrestar_Click);
            // 
            // btnDevolver
            // 
            this.btnDevolver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnDevolver.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDevolver.Location = new System.Drawing.Point(1081, 250);
            this.btnDevolver.Name = "btnDevolver";
            this.btnDevolver.Size = new System.Drawing.Size(193, 99);
            this.btnDevolver.TabIndex = 3;
            this.btnDevolver.Text = "DEVOLVER";
            this.btnDevolver.UseVisualStyleBackColor = false;
            this.btnDevolver.Click += new System.EventHandler(this.btnDevolver_Click);
            // 
            // txtDevolver
            // 
            this.txtDevolver.Location = new System.Drawing.Point(1066, 123);
            this.txtDevolver.Name = "txtDevolver";
            this.txtDevolver.Size = new System.Drawing.Size(221, 40);
            this.txtDevolver.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(51, 73);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(323, 32);
            this.label5.TabIndex = 6;
            this.label5.Text = "SELECCIONAR USUARIO:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(547, 73);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(282, 32);
            this.label6.TabIndex = 7;
            this.label6.Text = "SELECCIONAR LIBRO:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(945, 73);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(468, 32);
            this.label7.TabIndex = 8;
            this.label7.Text = "CODIGO DE LIBRO PARA DEVOLVER:";
            // 
            // dgvPrestamos
            // 
            this.dgvPrestamos.BackgroundColor = System.Drawing.SystemColors.Info;
            this.dgvPrestamos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrestamos.Location = new System.Drawing.Point(113, 449);
            this.dgvPrestamos.Name = "dgvPrestamos";
            this.dgvPrestamos.Size = new System.Drawing.Size(1261, 252);
            this.dgvPrestamos.TabIndex = 9;
            // 
            // tabUsuarios
            // 
            this.tabUsuarios.BackColor = System.Drawing.Color.AntiqueWhite;
            this.tabUsuarios.Controls.Add(this.label4);
            this.tabUsuarios.Controls.Add(this.label3);
            this.tabUsuarios.Controls.Add(this.label2);
            this.tabUsuarios.Controls.Add(this.dgvUsuarios);
            this.tabUsuarios.Controls.Add(this.btnUsuarioBuscar);
            this.tabUsuarios.Controls.Add(this.btnUsuarioLimpiar);
            this.tabUsuarios.Controls.Add(this.btnUsuarioEliminar);
            this.tabUsuarios.Controls.Add(this.btnUsuarioEditar);
            this.tabUsuarios.Controls.Add(this.btnUsuarioAgregar);
            this.tabUsuarios.Controls.Add(this.txtUsuarioBuscar);
            this.tabUsuarios.Controls.Add(this.txtUsuarioNombre);
            this.tabUsuarios.Controls.Add(this.txtUsuarioCodigo);
            this.tabUsuarios.Location = new System.Drawing.Point(4, 41);
            this.tabUsuarios.Name = "tabUsuarios";
            this.tabUsuarios.Padding = new System.Windows.Forms.Padding(3);
            this.tabUsuarios.Size = new System.Drawing.Size(1479, 747);
            this.tabUsuarios.TabIndex = 1;
            this.tabUsuarios.Text = "Usuarios";
            // 
            // txtUsuarioCodigo
            // 
            this.txtUsuarioCodigo.Location = new System.Drawing.Point(440, 69);
            this.txtUsuarioCodigo.Name = "txtUsuarioCodigo";
            this.txtUsuarioCodigo.Size = new System.Drawing.Size(230, 40);
            this.txtUsuarioCodigo.TabIndex = 0;
            // 
            // txtUsuarioNombre
            // 
            this.txtUsuarioNombre.Location = new System.Drawing.Point(440, 160);
            this.txtUsuarioNombre.Name = "txtUsuarioNombre";
            this.txtUsuarioNombre.Size = new System.Drawing.Size(384, 40);
            this.txtUsuarioNombre.TabIndex = 1;
            // 
            // txtUsuarioBuscar
            // 
            this.txtUsuarioBuscar.Location = new System.Drawing.Point(440, 260);
            this.txtUsuarioBuscar.Name = "txtUsuarioBuscar";
            this.txtUsuarioBuscar.Size = new System.Drawing.Size(384, 40);
            this.txtUsuarioBuscar.TabIndex = 2;
            // 
            // btnUsuarioAgregar
            // 
            this.btnUsuarioAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnUsuarioAgregar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsuarioAgregar.Location = new System.Drawing.Point(896, 69);
            this.btnUsuarioAgregar.Name = "btnUsuarioAgregar";
            this.btnUsuarioAgregar.Size = new System.Drawing.Size(182, 46);
            this.btnUsuarioAgregar.TabIndex = 3;
            this.btnUsuarioAgregar.Text = "AGREGAR";
            this.btnUsuarioAgregar.UseVisualStyleBackColor = false;
            this.btnUsuarioAgregar.Click += new System.EventHandler(this.btnUsuarioAgregar_Click);
            // 
            // btnUsuarioEditar
            // 
            this.btnUsuarioEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnUsuarioEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsuarioEditar.Location = new System.Drawing.Point(1196, 69);
            this.btnUsuarioEditar.Name = "btnUsuarioEditar";
            this.btnUsuarioEditar.Size = new System.Drawing.Size(183, 46);
            this.btnUsuarioEditar.TabIndex = 4;
            this.btnUsuarioEditar.Text = "EDITAR";
            this.btnUsuarioEditar.UseVisualStyleBackColor = false;
            this.btnUsuarioEditar.Click += new System.EventHandler(this.btnUsuarioEditar_Click);
            // 
            // btnUsuarioEliminar
            // 
            this.btnUsuarioEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnUsuarioEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsuarioEliminar.Location = new System.Drawing.Point(896, 160);
            this.btnUsuarioEliminar.Name = "btnUsuarioEliminar";
            this.btnUsuarioEliminar.Size = new System.Drawing.Size(182, 42);
            this.btnUsuarioEliminar.TabIndex = 5;
            this.btnUsuarioEliminar.Text = "ELIMINAR";
            this.btnUsuarioEliminar.UseVisualStyleBackColor = false;
            this.btnUsuarioEliminar.Click += new System.EventHandler(this.btnUsuarioEliminar_Click);
            // 
            // btnUsuarioLimpiar
            // 
            this.btnUsuarioLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnUsuarioLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsuarioLimpiar.Location = new System.Drawing.Point(1196, 162);
            this.btnUsuarioLimpiar.Name = "btnUsuarioLimpiar";
            this.btnUsuarioLimpiar.Size = new System.Drawing.Size(183, 46);
            this.btnUsuarioLimpiar.TabIndex = 6;
            this.btnUsuarioLimpiar.Text = "LIMPIAR";
            this.btnUsuarioLimpiar.UseVisualStyleBackColor = false;
            this.btnUsuarioLimpiar.Click += new System.EventHandler(this.btnUsuarioLimpiar_Click);
            // 
            // btnUsuarioBuscar
            // 
            this.btnUsuarioBuscar.BackColor = System.Drawing.Color.Aquamarine;
            this.btnUsuarioBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsuarioBuscar.Location = new System.Drawing.Point(1009, 260);
            this.btnUsuarioBuscar.Name = "btnUsuarioBuscar";
            this.btnUsuarioBuscar.Size = new System.Drawing.Size(260, 46);
            this.btnUsuarioBuscar.TabIndex = 7;
            this.btnUsuarioBuscar.Text = "BUSCAR";
            this.btnUsuarioBuscar.UseVisualStyleBackColor = false;
            this.btnUsuarioBuscar.Click += new System.EventHandler(this.btnUsuarioBuscar_Click);
            // 
            // dgvUsuarios
            // 
            this.dgvUsuarios.BackgroundColor = System.Drawing.SystemColors.Info;
            this.dgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsuarios.Location = new System.Drawing.Point(431, 365);
            this.dgvUsuarios.Name = "dgvUsuarios";
            this.dgvUsuarios.Size = new System.Drawing.Size(670, 356);
            this.dgvUsuarios.TabIndex = 8;
            this.dgvUsuarios.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsuarios_CellClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(104, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(291, 32);
            this.label2.TabIndex = 9;
            this.label2.Text = "CODIGO DE USUARIO:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(104, 177);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(297, 32);
            this.label3.TabIndex = 10;
            this.label3.Text = "NOMBRE DE USUARIO:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(104, 268);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(247, 32);
            this.label4.TabIndex = 11;
            this.label4.Text = "BUSCAR USUARIO:";
            // 
            // tabLibros
            // 
            this.tabLibros.BackColor = System.Drawing.Color.AntiqueWhite;
            this.tabLibros.Controls.Add(this.label10);
            this.tabLibros.Controls.Add(this.label9);
            this.tabLibros.Controls.Add(this.label8);
            this.tabLibros.Controls.Add(this.dgvLibros);
            this.tabLibros.Controls.Add(this.btnLibroBuscar);
            this.tabLibros.Controls.Add(this.btnLibroLimpiar);
            this.tabLibros.Controls.Add(this.btnLibroEliminar);
            this.tabLibros.Controls.Add(this.btnLibroEditar);
            this.tabLibros.Controls.Add(this.btnLibroAgregar);
            this.tabLibros.Controls.Add(this.txtLibroBuscar);
            this.tabLibros.Controls.Add(this.txtLibroAutor);
            this.tabLibros.Controls.Add(this.txtLibroTitulo);
            this.tabLibros.Controls.Add(this.txtLibroCodigo);
            this.tabLibros.Location = new System.Drawing.Point(4, 41);
            this.tabLibros.Name = "tabLibros";
            this.tabLibros.Padding = new System.Windows.Forms.Padding(3);
            this.tabLibros.Size = new System.Drawing.Size(1479, 747);
            this.tabLibros.TabIndex = 0;
            this.tabLibros.Text = "Libros";
            // 
            // txtLibroCodigo
            // 
            this.txtLibroCodigo.Location = new System.Drawing.Point(320, 48);
            this.txtLibroCodigo.Name = "txtLibroCodigo";
            this.txtLibroCodigo.Size = new System.Drawing.Size(224, 40);
            this.txtLibroCodigo.TabIndex = 0;
            // 
            // txtLibroTitulo
            // 
            this.txtLibroTitulo.Location = new System.Drawing.Point(320, 158);
            this.txtLibroTitulo.Name = "txtLibroTitulo";
            this.txtLibroTitulo.Size = new System.Drawing.Size(371, 40);
            this.txtLibroTitulo.TabIndex = 1;
            // 
            // txtLibroAutor
            // 
            this.txtLibroAutor.Location = new System.Drawing.Point(320, 256);
            this.txtLibroAutor.Name = "txtLibroAutor";
            this.txtLibroAutor.Size = new System.Drawing.Size(371, 40);
            this.txtLibroAutor.TabIndex = 2;
            // 
            // txtLibroBuscar
            // 
            this.txtLibroBuscar.Location = new System.Drawing.Point(1101, 161);
            this.txtLibroBuscar.Name = "txtLibroBuscar";
            this.txtLibroBuscar.Size = new System.Drawing.Size(224, 40);
            this.txtLibroBuscar.TabIndex = 3;
            // 
            // btnLibroAgregar
            // 
            this.btnLibroAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnLibroAgregar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLibroAgregar.Location = new System.Drawing.Point(794, 51);
            this.btnLibroAgregar.Name = "btnLibroAgregar";
            this.btnLibroAgregar.Size = new System.Drawing.Size(157, 38);
            this.btnLibroAgregar.TabIndex = 4;
            this.btnLibroAgregar.Text = "AGREGAR";
            this.btnLibroAgregar.UseVisualStyleBackColor = false;
            this.btnLibroAgregar.Click += new System.EventHandler(this.btnLibroAgregar_Click);
            // 
            // btnLibroEditar
            // 
            this.btnLibroEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnLibroEditar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLibroEditar.Location = new System.Drawing.Point(794, 125);
            this.btnLibroEditar.Name = "btnLibroEditar";
            this.btnLibroEditar.Size = new System.Drawing.Size(157, 38);
            this.btnLibroEditar.TabIndex = 5;
            this.btnLibroEditar.Text = "EDITAR";
            this.btnLibroEditar.UseVisualStyleBackColor = false;
            this.btnLibroEditar.Click += new System.EventHandler(this.btnLibroEditar_Click);
            // 
            // btnLibroEliminar
            // 
            this.btnLibroEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnLibroEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLibroEliminar.Location = new System.Drawing.Point(794, 259);
            this.btnLibroEliminar.Name = "btnLibroEliminar";
            this.btnLibroEliminar.Size = new System.Drawing.Size(163, 46);
            this.btnLibroEliminar.TabIndex = 6;
            this.btnLibroEliminar.Text = "ELIMINAR";
            this.btnLibroEliminar.UseVisualStyleBackColor = false;
            this.btnLibroEliminar.Click += new System.EventHandler(this.btnLibroEliminar_Click);
            // 
            // btnLibroLimpiar
            // 
            this.btnLibroLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnLibroLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLibroLimpiar.Location = new System.Drawing.Point(794, 197);
            this.btnLibroLimpiar.Name = "btnLibroLimpiar";
            this.btnLibroLimpiar.Size = new System.Drawing.Size(163, 43);
            this.btnLibroLimpiar.TabIndex = 7;
            this.btnLibroLimpiar.Text = "LIMPIAR";
            this.btnLibroLimpiar.UseVisualStyleBackColor = false;
            this.btnLibroLimpiar.Click += new System.EventHandler(this.btnLibroLimpiar_Click);
            // 
            // btnLibroBuscar
            // 
            this.btnLibroBuscar.BackColor = System.Drawing.Color.Turquoise;
            this.btnLibroBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLibroBuscar.Location = new System.Drawing.Point(1134, 238);
            this.btnLibroBuscar.Name = "btnLibroBuscar";
            this.btnLibroBuscar.Size = new System.Drawing.Size(157, 53);
            this.btnLibroBuscar.TabIndex = 8;
            this.btnLibroBuscar.Text = "BUSCAR";
            this.btnLibroBuscar.UseVisualStyleBackColor = false;
            this.btnLibroBuscar.Click += new System.EventHandler(this.btnLibroBuscar_Click);
            // 
            // dgvLibros
            // 
            this.dgvLibros.BackgroundColor = System.Drawing.SystemColors.Info;
            this.dgvLibros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLibros.Location = new System.Drawing.Point(70, 362);
            this.dgvLibros.Name = "dgvLibros";
            this.dgvLibros.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.dgvLibros.Size = new System.Drawing.Size(1318, 367);
            this.dgvLibros.TabIndex = 9;
            this.dgvLibros.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLibros_CellClick);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(64, 51);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(161, 32);
            this.label8.TabIndex = 10;
            this.label8.Text = "Codigo Libro:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(64, 161);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(181, 32);
            this.label9.TabIndex = 11;
            this.label9.Text = "Titulo del libro:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(64, 259);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(82, 32);
            this.label10.TabIndex = 12;
            this.label10.Text = "Autor:";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.AccessibleDescription = "";
            this.tabControl1.AccessibleName = "";
            this.tabControl1.Controls.Add(this.tabInicio);
            this.tabControl1.Controls.Add(this.tabLibros);
            this.tabControl1.Controls.Add(this.tabUsuarios);
            this.tabControl1.Controls.Add(this.tabPrestamos);
            this.tabControl1.Controls.Add(this.tabReportes);
            this.tabControl1.Font = new System.Drawing.Font("Palatino Linotype", 18F, System.Drawing.FontStyle.Bold);
            this.tabControl1.Location = new System.Drawing.Point(36, 40);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1487, 792);
            this.tabControl1.TabIndex = 0;
            // 
            // tabInicio
            // 
            this.tabInicio.BackColor = System.Drawing.Color.Beige;
            this.tabInicio.Controls.Add(this.pictureBox5);
            this.tabInicio.Controls.Add(this.pictureBox4);
            this.tabInicio.Controls.Add(this.pictureBox3);
            this.tabInicio.Controls.Add(this.pictureBox2);
            this.tabInicio.Controls.Add(this.pictureBox1);
            this.tabInicio.Controls.Add(this.btnIrReportes);
            this.tabInicio.Controls.Add(this.btnIrPrestamos);
            this.tabInicio.Controls.Add(this.btnIrUsuarios);
            this.tabInicio.Controls.Add(this.label18);
            this.tabInicio.Controls.Add(this.label17);
            this.tabInicio.Controls.Add(this.label16);
            this.tabInicio.Controls.Add(this.label15);
            this.tabInicio.Controls.Add(this.label14);
            this.tabInicio.Controls.Add(this.btnIrLibros);
            this.tabInicio.Controls.Add(this.label13);
            this.tabInicio.Controls.Add(this.label12);
            this.tabInicio.Controls.Add(this.label11);
            this.tabInicio.Location = new System.Drawing.Point(4, 41);
            this.tabInicio.Name = "tabInicio";
            this.tabInicio.Padding = new System.Windows.Forms.Padding(3);
            this.tabInicio.Size = new System.Drawing.Size(1479, 747);
            this.tabInicio.TabIndex = 4;
            this.tabInicio.Text = "INICIO";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Palatino Linotype", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Crimson;
            this.label11.Location = new System.Drawing.Point(307, 95);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(835, 50);
            this.label11.TabIndex = 0;
            this.label11.Text = "BIENVENIDO AL CONTROL DE BIBLIOTECA";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Palatino Linotype", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(1186, 682);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(273, 16);
            this.label12.TabIndex = 1;
            this.label12.Text = "HECHO POR: ANGEL GABRIEL NAVARO PEREZ";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Palatino Linotype", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(1186, 711);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(124, 16);
            this.label13.TabIndex = 2;
            this.label13.Text = "CARNET: 0903-24-914";
            // 
            // btnIrLibros
            // 
            this.btnIrLibros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnIrLibros.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIrLibros.Location = new System.Drawing.Point(59, 589);
            this.btnIrLibros.Name = "btnIrLibros";
            this.btnIrLibros.Size = new System.Drawing.Size(225, 51);
            this.btnIrLibros.TabIndex = 3;
            this.btnIrLibros.Text = "IR";
            this.btnIrLibros.UseVisualStyleBackColor = false;
            this.btnIrLibros.Click += new System.EventHandler(this.btnIrLibros_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(164, 249);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(265, 32);
            this.label14.TabIndex = 4;
            this.label14.Text = "OPCIONES RAPIDAS";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(95, 363);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(163, 32);
            this.label15.TabIndex = 5;
            this.label15.Text = "VER LIBROS";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(476, 363);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(204, 32);
            this.label16.TabIndex = 6;
            this.label16.Text = "VER USUARIOS";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(838, 363);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(168, 32);
            this.label17.TabIndex = 7;
            this.label17.Text = "PRESTAMOS";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(1183, 363);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(144, 32);
            this.label18.TabIndex = 8;
            this.label18.Text = "REPORTES";
            // 
            // btnIrUsuarios
            // 
            this.btnIrUsuarios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnIrUsuarios.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIrUsuarios.Location = new System.Drawing.Point(455, 589);
            this.btnIrUsuarios.Name = "btnIrUsuarios";
            this.btnIrUsuarios.Size = new System.Drawing.Size(225, 51);
            this.btnIrUsuarios.TabIndex = 9;
            this.btnIrUsuarios.Text = "IR";
            this.btnIrUsuarios.UseVisualStyleBackColor = false;
            this.btnIrUsuarios.Click += new System.EventHandler(this.btnIrUsuarios_Click);
            // 
            // btnIrPrestamos
            // 
            this.btnIrPrestamos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnIrPrestamos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIrPrestamos.Location = new System.Drawing.Point(815, 589);
            this.btnIrPrestamos.Name = "btnIrPrestamos";
            this.btnIrPrestamos.Size = new System.Drawing.Size(225, 51);
            this.btnIrPrestamos.TabIndex = 10;
            this.btnIrPrestamos.Text = "IR";
            this.btnIrPrestamos.UseVisualStyleBackColor = false;
            this.btnIrPrestamos.Click += new System.EventHandler(this.btnIrPrestamos_Click);
            // 
            // btnIrReportes
            // 
            this.btnIrReportes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnIrReportes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIrReportes.Location = new System.Drawing.Point(1149, 589);
            this.btnIrReportes.Name = "btnIrReportes";
            this.btnIrReportes.Size = new System.Drawing.Size(225, 51);
            this.btnIrReportes.TabIndex = 11;
            this.btnIrReportes.Text = "IR";
            this.btnIrReportes.UseVisualStyleBackColor = false;
            this.btnIrReportes.Click += new System.EventHandler(this.btnIrReportes_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1268, 31);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(191, 152);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(79, 415);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(191, 152);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 13;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(482, 415);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(191, 152);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 14;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(815, 415);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(191, 152);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 15;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(1163, 415);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(191, 152);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 16;
            this.pictureBox5.TabStop = false;
            // 
            // FrmBiblioteca
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PowderBlue;
            this.ClientSize = new System.Drawing.Size(1577, 900);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tabControl1);
            this.Name = "FrmBiblioteca";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.FrmBiblioteca_Load);
            this.tabReportes.ResumeLayout(false);
            this.tabReportes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTop5)).EndInit();
            this.tabPrestamos.ResumeLayout(false);
            this.tabPrestamos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).EndInit();
            this.tabUsuarios.ResumeLayout(false);
            this.tabUsuarios.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
            this.tabLibros.ResumeLayout(false);
            this.tabLibros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabInicio.ResumeLayout(false);
            this.tabInicio.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabReportes;
        private System.Windows.Forms.Button btnActualizarReportes;
        private System.Windows.Forms.DataGridView dgvTop5;
        private System.Windows.Forms.Label lblMenosPrestado;
        private System.Windows.Forms.Label lblMasPrestado;
        private System.Windows.Forms.Label lblPrestados;
        private System.Windows.Forms.Label lblDisponibles;
        private System.Windows.Forms.TabPage tabPrestamos;
        private System.Windows.Forms.DataGridView dgvPrestamos;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtDevolver;
        private System.Windows.Forms.Button btnDevolver;
        private System.Windows.Forms.Button btnPrestar;
        private System.Windows.Forms.ComboBox cmbPrestamoLibro;
        private System.Windows.Forms.ComboBox cmbPrestamoUsuario;
        private System.Windows.Forms.TabPage tabUsuarios;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvUsuarios;
        private System.Windows.Forms.Button btnUsuarioBuscar;
        private System.Windows.Forms.Button btnUsuarioLimpiar;
        private System.Windows.Forms.Button btnUsuarioEliminar;
        private System.Windows.Forms.Button btnUsuarioEditar;
        private System.Windows.Forms.Button btnUsuarioAgregar;
        private System.Windows.Forms.TextBox txtUsuarioBuscar;
        private System.Windows.Forms.TextBox txtUsuarioNombre;
        private System.Windows.Forms.TextBox txtUsuarioCodigo;
        private System.Windows.Forms.TabPage tabLibros;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dgvLibros;
        private System.Windows.Forms.Button btnLibroBuscar;
        private System.Windows.Forms.Button btnLibroLimpiar;
        private System.Windows.Forms.Button btnLibroEliminar;
        private System.Windows.Forms.Button btnLibroEditar;
        private System.Windows.Forms.Button btnLibroAgregar;
        private System.Windows.Forms.TextBox txtLibroBuscar;
        private System.Windows.Forms.TextBox txtLibroAutor;
        private System.Windows.Forms.TextBox txtLibroTitulo;
        private System.Windows.Forms.TextBox txtLibroCodigo;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabInicio;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnIrLibros;
        private System.Windows.Forms.Button btnIrPrestamos;
        private System.Windows.Forms.Button btnIrUsuarios;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Button btnIrReportes;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

