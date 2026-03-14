namespace Ejercicio8
{
    partial class FormPartido
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbEquipo1 = new System.Windows.Forms.ComboBox();
            this.cmbEquipo2 = new System.Windows.Forms.ComboBox();
            this.txtGoles1 = new System.Windows.Forms.TextBox();
            this.btnAgregarPartido = new System.Windows.Forms.Button();
            this.txtGoles2 = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.cmbJugador1 = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtGolesJugador1 = new System.Windows.Forms.TextBox();
            this.txtGolesJugador2 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbJugador2 = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbEquipo1
            // 
            this.cmbEquipo1.FormattingEnabled = true;
            this.cmbEquipo1.Location = new System.Drawing.Point(110, 82);
            this.cmbEquipo1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbEquipo1.Name = "cmbEquipo1";
            this.cmbEquipo1.Size = new System.Drawing.Size(206, 28);
            this.cmbEquipo1.TabIndex = 0;
            this.cmbEquipo1.SelectedIndexChanged += new System.EventHandler(this.cmbEquipo1_SelectedIndexChanged);
            // 
            // cmbEquipo2
            // 
            this.cmbEquipo2.FormattingEnabled = true;
            this.cmbEquipo2.Location = new System.Drawing.Point(554, 82);
            this.cmbEquipo2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbEquipo2.Name = "cmbEquipo2";
            this.cmbEquipo2.Size = new System.Drawing.Size(206, 28);
            this.cmbEquipo2.TabIndex = 1;
            // 
            // txtGoles1
            // 
            this.txtGoles1.Location = new System.Drawing.Point(110, 158);
            this.txtGoles1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtGoles1.Name = "txtGoles1";
            this.txtGoles1.Size = new System.Drawing.Size(206, 26);
            this.txtGoles1.TabIndex = 2;
            // 
            // btnAgregarPartido
            // 
            this.btnAgregarPartido.Location = new System.Drawing.Point(110, 286);
            this.btnAgregarPartido.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnAgregarPartido.Name = "btnAgregarPartido";
            this.btnAgregarPartido.Size = new System.Drawing.Size(207, 29);
            this.btnAgregarPartido.TabIndex = 3;
            this.btnAgregarPartido.Text = "Agregar Encuentro";
            this.btnAgregarPartido.UseVisualStyleBackColor = true;
            this.btnAgregarPartido.Click += new System.EventHandler(this.btnAgregarPartido_Click);
            // 
            // txtGoles2
            // 
            this.txtGoles2.Location = new System.Drawing.Point(554, 158);
            this.txtGoles2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtGoles2.Name = "txtGoles2";
            this.txtGoles2.Size = new System.Drawing.Size(206, 26);
            this.txtGoles2.TabIndex = 4;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(110, 359);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(650, 250);
            this.dataGridView1.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(331, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(236, 38);
            this.label1.TabIndex = 6;
            this.label1.Text = "ENCUENTRO";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(420, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 20);
            this.label2.TabIndex = 7;
            this.label2.Tag = "";
            this.label2.Text = "VS";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(184, 134);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "Goles:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(629, 134);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 20);
            this.label4.TabIndex = 9;
            this.label4.Text = "Goles:";
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(324, 286);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(207, 29);
            this.btnSalir.TabIndex = 10;
            this.btnSalir.Text = "SALIR";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(554, 286);
            this.btnActualizar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(207, 29);
            this.btnActualizar.TabIndex = 11;
            this.btnActualizar.Text = "Actualizar Tabla";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // cmbJugador1
            // 
            this.cmbJugador1.FormattingEnabled = true;
            this.cmbJugador1.Location = new System.Drawing.Point(110, 239);
            this.cmbJugador1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbJugador1.Name = "cmbJugador1";
            this.cmbJugador1.Size = new System.Drawing.Size(206, 28);
            this.cmbJugador1.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(156, 215);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 20);
            this.label5.TabIndex = 14;
            this.label5.Text = "Jugador de gol:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(603, 215);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(118, 20);
            this.label6.TabIndex = 15;
            this.label6.Text = "Jugador de gol:";
            // 
            // txtGolesJugador1
            // 
            this.txtGolesJugador1.Location = new System.Drawing.Point(338, 239);
            this.txtGolesJugador1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtGolesJugador1.Name = "txtGolesJugador1";
            this.txtGolesJugador1.Size = new System.Drawing.Size(72, 26);
            this.txtGolesJugador1.TabIndex = 16;
            // 
            // txtGolesJugador2
            // 
            this.txtGolesJugador2.Location = new System.Drawing.Point(783, 241);
            this.txtGolesJugador2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtGolesJugador2.Name = "txtGolesJugador2";
            this.txtGolesJugador2.Size = new System.Drawing.Size(72, 26);
            this.txtGolesJugador2.TabIndex = 17;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(334, 215);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 20);
            this.label7.TabIndex = 18;
            this.label7.Text = "Goles:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(780, 215);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 20);
            this.label8.TabIndex = 19;
            this.label8.Text = "Goles:";
            // 
            // cmbJugador2
            // 
            this.cmbJugador2.FormattingEnabled = true;
            this.cmbJugador2.Location = new System.Drawing.Point(554, 239);
            this.cmbJugador2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbJugador2.Name = "cmbJugador2";
            this.cmbJugador2.Size = new System.Drawing.Size(206, 28);
            this.cmbJugador2.TabIndex = 20;
            // 
            // FormPartido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 669);
            this.Controls.Add(this.cmbJugador2);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtGolesJugador2);
            this.Controls.Add(this.txtGolesJugador1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbJugador1);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtGoles2);
            this.Controls.Add(this.btnAgregarPartido);
            this.Controls.Add(this.txtGoles1);
            this.Controls.Add(this.cmbEquipo2);
            this.Controls.Add(this.cmbEquipo1);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormPartido";
            this.Text = "FormPartido";
            this.Load += new System.EventHandler(this.FormPartido_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbEquipo1;
        private System.Windows.Forms.ComboBox cmbEquipo2;
        private System.Windows.Forms.TextBox txtGoles1;
        private System.Windows.Forms.Button btnAgregarPartido;
        private System.Windows.Forms.TextBox txtGoles2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.ComboBox cmbJugador1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtGolesJugador1;
        private System.Windows.Forms.TextBox txtGolesJugador2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbJugador2;
    }
}