namespace Ejercicio8
{
    partial class FormEstadisticas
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
            this.btngoleador = new System.Windows.Forms.Button();
            this.btnequipobest = new System.Windows.Forms.Button();
            this.txtBusquedaJugador = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btngoleador
            // 
            this.btngoleador.Location = new System.Drawing.Point(52, 78);
            this.btngoleador.Name = "btngoleador";
            this.btngoleador.Size = new System.Drawing.Size(171, 51);
            this.btngoleador.TabIndex = 0;
            this.btngoleador.Text = "Mostrar Maximo Goleador";
            this.btngoleador.UseVisualStyleBackColor = true;
            this.btngoleador.Click += new System.EventHandler(this.btngoleador_Click);
            // 
            // btnequipobest
            // 
            this.btnequipobest.Location = new System.Drawing.Point(550, 78);
            this.btnequipobest.Name = "btnequipobest";
            this.btnequipobest.Size = new System.Drawing.Size(171, 51);
            this.btnequipobest.TabIndex = 1;
            this.btnequipobest.Text = "Mostrar Equipo Con Mas Puntos";
            this.btnequipobest.UseVisualStyleBackColor = true;
            this.btnequipobest.Click += new System.EventHandler(this.btnequipobest_Click);
            // 
            // txtBusquedaJugador
            // 
            this.txtBusquedaJugador.Location = new System.Drawing.Point(281, 193);
            this.txtBusquedaJugador.Name = "txtBusquedaJugador";
            this.txtBusquedaJugador.Size = new System.Drawing.Size(171, 22);
            this.txtBusquedaJugador.TabIndex = 2;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(490, 193);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(171, 22);
            this.btnBuscar.TabIndex = 3;
            this.btnBuscar.Text = "Buscar Jugador";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(52, 234);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(714, 181);
            this.dataGridView1.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(291, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 32);
            this.label1.TabIndex = 5;
            this.label1.Text = "CONSULTAS";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(87, 199);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(176, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Ingrese Nombre de Jugador";
            // 
            // FormEstadisticas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 490);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.txtBusquedaJugador);
            this.Controls.Add(this.btnequipobest);
            this.Controls.Add(this.btngoleador);
            this.Name = "FormEstadisticas";
            this.Text = "FormEstadisticas";
            this.Load += new System.EventHandler(this.FormEstadisticas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btngoleador;
        private System.Windows.Forms.Button btnequipobest;
        private System.Windows.Forms.TextBox txtBusquedaJugador;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}