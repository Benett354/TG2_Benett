namespace _6.Control_de_asistencia_con_métricas
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lstEstudiantes = new System.Windows.Forms.ListBox();
            this.btnAddEstudiante = new System.Windows.Forms.Button();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtCarne = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lstSesiones = new System.Windows.Forms.ListBox();
            this.btnAddSesion = new System.Windows.Forms.Button();
            this.txtTema = new System.Windows.Forms.TextBox();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.chkPresente = new System.Windows.Forms.CheckBox();
            this.cboSesion = new System.Windows.Forms.ComboBox();
            this.cboEstudiante = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.dgvReporte = new System.Windows.Forms.DataGridView();
            this.lblMayor = new System.Windows.Forms.Label();
            this.lblMenor = new System.Windows.Forms.Label();
            this.lblNoCumplen = new System.Windows.Forms.Label();
            this.btnReporte = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.nudMinimo = new System.Windows.Forms.NumericUpDown();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.dgvBusqueda = new System.Windows.Forms.DataGridView();
            this.btnBuscarFecha = new System.Windows.Forms.Button();
            this.dtpBuscarFecha = new System.Windows.Forms.DateTimePicker();
            this.btnBuscarEst = new System.Windows.Forms.Button();
            this.cboBuscarEst = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReporte)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinimo)).BeginInit();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBusqueda)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Carné:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lstEstudiantes);
            this.groupBox1.Controls.Add(this.btnAddEstudiante);
            this.groupBox1.Controls.Add(this.txtNombre);
            this.groupBox1.Controls.Add(this.txtCarne);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(390, 203);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Estudiantes";
            // 
            // lstEstudiantes
            // 
            this.lstEstudiantes.FormattingEnabled = true;
            this.lstEstudiantes.ItemHeight = 16;
            this.lstEstudiantes.Location = new System.Drawing.Point(18, 93);
            this.lstEstudiantes.Name = "lstEstudiantes";
            this.lstEstudiantes.Size = new System.Drawing.Size(337, 68);
            this.lstEstudiantes.TabIndex = 2;
            // 
            // btnAddEstudiante
            // 
            this.btnAddEstudiante.Location = new System.Drawing.Point(264, 33);
            this.btnAddEstudiante.Name = "btnAddEstudiante";
            this.btnAddEstudiante.Size = new System.Drawing.Size(91, 26);
            this.btnAddEstudiante.TabIndex = 3;
            this.btnAddEstudiante.Text = "Agregar";
            this.btnAddEstudiante.UseVisualStyleBackColor = true;
            this.btnAddEstudiante.Click += new System.EventHandler(this.btnAddEstudiante_Click_1);
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(91, 65);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(167, 22);
            this.txtNombre.TabIndex = 2;
            // 
            // txtCarne
            // 
            this.txtCarne.Location = new System.Drawing.Point(91, 33);
            this.txtCarne.Name = "txtCarne";
            this.txtCarne.Size = new System.Drawing.Size(167, 22);
            this.txtCarne.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Nombre:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lstSesiones);
            this.groupBox2.Controls.Add(this.btnAddSesion);
            this.groupBox2.Controls.Add(this.txtTema);
            this.groupBox2.Controls.Add(this.dtpFecha);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Location = new System.Drawing.Point(408, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(559, 203);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Sesiones";
            // 
            // lstSesiones
            // 
            this.lstSesiones.FormattingEnabled = true;
            this.lstSesiones.ItemHeight = 16;
            this.lstSesiones.Location = new System.Drawing.Point(28, 96);
            this.lstSesiones.Name = "lstSesiones";
            this.lstSesiones.Size = new System.Drawing.Size(430, 84);
            this.lstSesiones.TabIndex = 5;
            // 
            // btnAddSesion
            // 
            this.btnAddSesion.Location = new System.Drawing.Point(363, 30);
            this.btnAddSesion.Name = "btnAddSesion";
            this.btnAddSesion.Size = new System.Drawing.Size(114, 29);
            this.btnAddSesion.TabIndex = 4;
            this.btnAddSesion.Text = "Agregar";
            this.btnAddSesion.UseVisualStyleBackColor = true;
            this.btnAddSesion.Click += new System.EventHandler(this.btnAddSesion_Click_1);
            // 
            // txtTema
            // 
            this.txtTema.Location = new System.Drawing.Point(104, 68);
            this.txtTema.Name = "txtTema";
            this.txtTema.Size = new System.Drawing.Size(251, 22);
            this.txtTema.TabIndex = 3;
            // 
            // dtpFecha
            // 
            this.dtpFecha.Location = new System.Drawing.Point(99, 30);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(256, 22);
            this.dtpFecha.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(25, 68);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Tema:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 39);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Fecha:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnRegistrar);
            this.groupBox3.Controls.Add(this.chkPresente);
            this.groupBox3.Controls.Add(this.cboSesion);
            this.groupBox3.Controls.Add(this.cboEstudiante);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Location = new System.Drawing.Point(12, 221);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(418, 155);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Asistencia";
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(261, 101);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(108, 32);
            this.btnRegistrar.TabIndex = 5;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click_1);
            // 
            // chkPresente
            // 
            this.chkPresente.AutoSize = true;
            this.chkPresente.Location = new System.Drawing.Point(99, 108);
            this.chkPresente.Name = "chkPresente";
            this.chkPresente.Size = new System.Drawing.Size(83, 20);
            this.chkPresente.TabIndex = 4;
            this.chkPresente.Text = "Presente";
            this.chkPresente.UseVisualStyleBackColor = true;
            // 
            // cboSesion
            // 
            this.cboSesion.FormattingEnabled = true;
            this.cboSesion.Location = new System.Drawing.Point(99, 60);
            this.cboSesion.Name = "cboSesion";
            this.cboSesion.Size = new System.Drawing.Size(270, 24);
            this.cboSesion.TabIndex = 3;
            // 
            // cboEstudiante
            // 
            this.cboEstudiante.FormattingEnabled = true;
            this.cboEstudiante.Location = new System.Drawing.Point(99, 27);
            this.cboEstudiante.Name = "cboEstudiante";
            this.cboEstudiante.Size = new System.Drawing.Size(270, 24);
            this.cboEstudiante.TabIndex = 2;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(25, 68);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(49, 16);
            this.label6.TabIndex = 1;
            this.label6.Text = "Sesión";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 36);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 16);
            this.label5.TabIndex = 0;
            this.label5.Text = "Estudiante:";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.dgvReporte);
            this.groupBox4.Controls.Add(this.lblMayor);
            this.groupBox4.Controls.Add(this.lblMenor);
            this.groupBox4.Controls.Add(this.lblNoCumplen);
            this.groupBox4.Controls.Add(this.btnReporte);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.nudMinimo);
            this.groupBox4.Location = new System.Drawing.Point(15, 382);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(430, 308);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Reporte";
            // 
            // dgvReporte
            // 
            this.dgvReporte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReporte.Location = new System.Drawing.Point(6, 155);
            this.dgvReporte.Name = "dgvReporte";
            this.dgvReporte.RowHeadersWidth = 51;
            this.dgvReporte.RowTemplate.Height = 24;
            this.dgvReporte.Size = new System.Drawing.Size(418, 147);
            this.dgvReporte.TabIndex = 6;
            // 
            // lblMayor
            // 
            this.lblMayor.AutoSize = true;
            this.lblMayor.Location = new System.Drawing.Point(26, 65);
            this.lblMayor.Name = "lblMayor";
            this.lblMayor.Size = new System.Drawing.Size(59, 16);
            this.lblMayor.TabIndex = 5;
            this.lblMayor.Text = "MAYOR:";
            // 
            // lblMenor
            // 
            this.lblMenor.AutoSize = true;
            this.lblMenor.Location = new System.Drawing.Point(26, 95);
            this.lblMenor.Name = "lblMenor";
            this.lblMenor.Size = new System.Drawing.Size(60, 16);
            this.lblMenor.TabIndex = 4;
            this.lblMenor.Text = "MENOR:";
            // 
            // lblNoCumplen
            // 
            this.lblNoCumplen.AutoSize = true;
            this.lblNoCumplen.Location = new System.Drawing.Point(26, 122);
            this.lblNoCumplen.Name = "lblNoCumplen";
            this.lblNoCumplen.Size = new System.Drawing.Size(88, 16);
            this.lblNoCumplen.TabIndex = 3;
            this.lblNoCumplen.Text = "NO CUMPLE:";
            // 
            // btnReporte
            // 
            this.btnReporte.Location = new System.Drawing.Point(257, 31);
            this.btnReporte.Name = "btnReporte";
            this.btnReporte.Size = new System.Drawing.Size(95, 25);
            this.btnReporte.TabIndex = 2;
            this.btnReporte.Text = "Generar reporte";
            this.btnReporte.UseVisualStyleBackColor = true;
            this.btnReporte.Click += new System.EventHandler(this.btnReporte_Click_1);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(19, 31);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 16);
            this.label7.TabIndex = 1;
            this.label7.Text = "Porcentaje ";
            // 
            // nudMinimo
            // 
            this.nudMinimo.Location = new System.Drawing.Point(114, 31);
            this.nudMinimo.Name = "nudMinimo";
            this.nudMinimo.Size = new System.Drawing.Size(107, 22);
            this.nudMinimo.TabIndex = 0;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.dgvBusqueda);
            this.groupBox5.Controls.Add(this.btnBuscarFecha);
            this.groupBox5.Controls.Add(this.dtpBuscarFecha);
            this.groupBox5.Controls.Add(this.btnBuscarEst);
            this.groupBox5.Controls.Add(this.cboBuscarEst);
            this.groupBox5.Controls.Add(this.label8);
            this.groupBox5.Location = new System.Drawing.Point(445, 230);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(522, 386);
            this.groupBox5.TabIndex = 5;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Búsqueda";
            // 
            // dgvBusqueda
            // 
            this.dgvBusqueda.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBusqueda.Location = new System.Drawing.Point(6, 163);
            this.dgvBusqueda.Name = "dgvBusqueda";
            this.dgvBusqueda.RowHeadersWidth = 51;
            this.dgvBusqueda.RowTemplate.Height = 24;
            this.dgvBusqueda.Size = new System.Drawing.Size(510, 217);
            this.dgvBusqueda.TabIndex = 6;
            // 
            // btnBuscarFecha
            // 
            this.btnBuscarFecha.Location = new System.Drawing.Point(210, 73);
            this.btnBuscarFecha.Name = "btnBuscarFecha";
            this.btnBuscarFecha.Size = new System.Drawing.Size(170, 34);
            this.btnBuscarFecha.TabIndex = 5;
            this.btnBuscarFecha.Text = "Buscar x Fecha";
            this.btnBuscarFecha.UseVisualStyleBackColor = true;
            this.btnBuscarFecha.Click += new System.EventHandler(this.btnBuscarFecha_Click_1);
            // 
            // dtpBuscarFecha
            // 
            this.dtpBuscarFecha.Location = new System.Drawing.Point(27, 125);
            this.dtpBuscarFecha.Name = "dtpBuscarFecha";
            this.dtpBuscarFecha.Size = new System.Drawing.Size(353, 22);
            this.dtpBuscarFecha.TabIndex = 4;
            // 
            // btnBuscarEst
            // 
            this.btnBuscarEst.Location = new System.Drawing.Point(22, 73);
            this.btnBuscarEst.Name = "btnBuscarEst";
            this.btnBuscarEst.Size = new System.Drawing.Size(168, 34);
            this.btnBuscarEst.TabIndex = 3;
            this.btnBuscarEst.Text = "Buscar Estudiante";
            this.btnBuscarEst.UseVisualStyleBackColor = true;
            this.btnBuscarEst.Click += new System.EventHandler(this.btnBuscarEst_Click_1);
            // 
            // cboBuscarEst
            // 
            this.cboBuscarEst.FormattingEnabled = true;
            this.cboBuscarEst.Location = new System.Drawing.Point(92, 37);
            this.cboBuscarEst.Name = "cboBuscarEst";
            this.cboBuscarEst.Size = new System.Drawing.Size(354, 24);
            this.cboBuscarEst.TabIndex = 2;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(19, 45);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(49, 16);
            this.label8.TabIndex = 1;
            this.label8.Text = "Buscar";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(979, 702);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "CONTROL";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReporte)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinimo)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBusqueda)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox lstEstudiantes;
        private System.Windows.Forms.Button btnAddEstudiante;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtCarne;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox lstSesiones;
        private System.Windows.Forms.Button btnAddSesion;
        private System.Windows.Forms.TextBox txtTema;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.CheckBox chkPresente;
        private System.Windows.Forms.ComboBox cboSesion;
        private System.Windows.Forms.ComboBox cboEstudiante;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label lblMayor;
        private System.Windows.Forms.Label lblMenor;
        private System.Windows.Forms.Label lblNoCumplen;
        private System.Windows.Forms.Button btnReporte;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudMinimo;
        private System.Windows.Forms.DataGridView dgvReporte;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.ComboBox cboBuscarEst;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dgvBusqueda;
        private System.Windows.Forms.Button btnBuscarFecha;
        private System.Windows.Forms.DateTimePicker dtpBuscarFecha;
        private System.Windows.Forms.Button btnBuscarEst;
    }
}

