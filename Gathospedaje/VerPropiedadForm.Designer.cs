namespace Gathospedaje
{
    partial class VerPropiedadForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VerPropiedadForm));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.gbPropiedad = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblValor = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblNumero = new System.Windows.Forms.Label();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblPlazo = new System.Windows.Forms.Label();
            this.lblCapacidad = new System.Windows.Forms.Label();
            this.lblMin = new System.Windows.Forms.Label();
            this.lblCap = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbServicios = new System.Windows.Forms.ListBox();
            this.gbHabitaciones = new System.Windows.Forms.GroupBox();
            this.lbHabitaciones = new System.Windows.Forms.ListBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.pcImagen = new System.Windows.Forms.PictureBox();
            this.btnSubir = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.btnSiguiente = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.archivoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importarCalendarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportarCalendarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mcReservas = new System.Windows.Forms.MonthCalendar();
            this.lblHabitacion = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.gbPropiedad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.gbHabitaciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcImagen)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tipo";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nombre";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 116);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Dirección";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(404, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Número";
            // 
            // gbPropiedad
            // 
            this.gbPropiedad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.gbPropiedad.Controls.Add(this.pictureBox1);
            this.gbPropiedad.Controls.Add(this.lblValor);
            this.gbPropiedad.Controls.Add(this.label5);
            this.gbPropiedad.Controls.Add(this.lblNumero);
            this.gbPropiedad.Controls.Add(this.lblDireccion);
            this.gbPropiedad.Controls.Add(this.lblNombre);
            this.gbPropiedad.Controls.Add(this.lblTipo);
            this.gbPropiedad.Controls.Add(this.label1);
            this.gbPropiedad.Controls.Add(this.label4);
            this.gbPropiedad.Controls.Add(this.label2);
            this.gbPropiedad.Controls.Add(this.label3);
            this.gbPropiedad.Location = new System.Drawing.Point(12, 46);
            this.gbPropiedad.Name = "gbPropiedad";
            this.gbPropiedad.Size = new System.Drawing.Size(568, 175);
            this.gbPropiedad.TabIndex = 4;
            this.gbPropiedad.TabStop = false;
            this.gbPropiedad.Text = "Propiedad";
            this.gbPropiedad.Enter += new System.EventHandler(this.gbPropiedad_Enter);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Gathospedaje.Properties.Resources._2_estrellas;
            this.pictureBox1.Location = new System.Drawing.Point(408, 45);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(112, 55);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Visible = false;
            // 
            // lblValor
            // 
            this.lblValor.AutoSize = true;
            this.lblValor.Location = new System.Drawing.Point(467, 152);
            this.lblValor.Name = "lblValor";
            this.lblValor.Size = new System.Drawing.Size(51, 20);
            this.lblValor.TabIndex = 15;
            this.lblValor.Text = "label6";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(382, 152);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 20);
            this.label5.TabIndex = 14;
            this.label5.Text = "Precio";
            // 
            // lblNumero
            // 
            this.lblNumero.AutoSize = true;
            this.lblNumero.Location = new System.Drawing.Point(489, 22);
            this.lblNumero.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(51, 20);
            this.lblNumero.TabIndex = 8;
            this.lblNumero.Text = "label8";
            // 
            // lblDireccion
            // 
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Location = new System.Drawing.Point(123, 116);
            this.lblDireccion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Size = new System.Drawing.Size(51, 20);
            this.lblDireccion.TabIndex = 7;
            this.lblDireccion.Text = "label7";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(123, 75);
            this.lblNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(51, 20);
            this.lblNombre.TabIndex = 6;
            this.lblNombre.Text = "label6";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(123, 38);
            this.lblTipo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(51, 20);
            this.lblTipo.TabIndex = 5;
            this.lblTipo.Text = "label5";
            // 
            // lblPlazo
            // 
            this.lblPlazo.AutoSize = true;
            this.lblPlazo.Location = new System.Drawing.Point(140, 64);
            this.lblPlazo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPlazo.Name = "lblPlazo";
            this.lblPlazo.Size = new System.Drawing.Size(48, 20);
            this.lblPlazo.TabIndex = 13;
            this.lblPlazo.Text = "Plazo";
            // 
            // lblCapacidad
            // 
            this.lblCapacidad.AutoSize = true;
            this.lblCapacidad.Location = new System.Drawing.Point(140, 26);
            this.lblCapacidad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCapacidad.Name = "lblCapacidad";
            this.lblCapacidad.Size = new System.Drawing.Size(85, 20);
            this.lblCapacidad.TabIndex = 12;
            this.lblCapacidad.Text = "Capacidad";
            // 
            // lblMin
            // 
            this.lblMin.AutoSize = true;
            this.lblMin.Location = new System.Drawing.Point(8, 64);
            this.lblMin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMin.Name = "lblMin";
            this.lblMin.Size = new System.Drawing.Size(102, 20);
            this.lblMin.TabIndex = 11;
            this.lblMin.Text = "Plazo minimo";
            this.lblMin.Visible = false;
            // 
            // lblCap
            // 
            this.lblCap.AutoSize = true;
            this.lblCap.Location = new System.Drawing.Point(8, 26);
            this.lblCap.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCap.Name = "lblCap";
            this.lblCap.Size = new System.Drawing.Size(85, 20);
            this.lblCap.TabIndex = 10;
            this.lblCap.Text = "Capacidad";
            this.lblCap.Visible = false;
            this.lblCap.Click += new System.EventHandler(this.lblCap_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbServicios);
            this.groupBox1.Location = new System.Drawing.Point(12, 239);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(204, 181);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Servicios";
            // 
            // lbServicios
            // 
            this.lbServicios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.lbServicios.FormattingEnabled = true;
            this.lbServicios.ItemHeight = 20;
            this.lbServicios.Location = new System.Drawing.Point(9, 26);
            this.lbServicios.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lbServicios.Name = "lbServicios";
            this.lbServicios.Size = new System.Drawing.Size(178, 144);
            this.lbServicios.TabIndex = 0;
            this.lbServicios.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // gbHabitaciones
            // 
            this.gbHabitaciones.Controls.Add(this.lbHabitaciones);
            this.gbHabitaciones.Controls.Add(this.lblCap);
            this.gbHabitaciones.Controls.Add(this.lblMin);
            this.gbHabitaciones.Controls.Add(this.lblPlazo);
            this.gbHabitaciones.Controls.Add(this.lblCapacidad);
            this.gbHabitaciones.Location = new System.Drawing.Point(222, 239);
            this.gbHabitaciones.Name = "gbHabitaciones";
            this.gbHabitaciones.Size = new System.Drawing.Size(338, 181);
            this.gbHabitaciones.TabIndex = 6;
            this.gbHabitaciones.TabStop = false;
            this.gbHabitaciones.Text = "Habitaciones";
            this.gbHabitaciones.Visible = false;
            this.gbHabitaciones.Enter += new System.EventHandler(this.gbHabitaciones_Enter);
            // 
            // lbHabitaciones
            // 
            this.lbHabitaciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.lbHabitaciones.FormattingEnabled = true;
            this.lbHabitaciones.ItemHeight = 20;
            this.lbHabitaciones.Location = new System.Drawing.Point(6, 25);
            this.lbHabitaciones.Name = "lbHabitaciones";
            this.lbHabitaciones.Size = new System.Drawing.Size(318, 144);
            this.lbHabitaciones.TabIndex = 0;
            this.lbHabitaciones.Visible = false;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.IndianRed;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(1254, 435);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(120, 48);
            this.btnCancelar.TabIndex = 10;
            this.btnCancelar.Text = "Cerrar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // pcImagen
            // 
            this.pcImagen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pcImagen.Location = new System.Drawing.Point(951, 46);
            this.pcImagen.Name = "pcImagen";
            this.pcImagen.Size = new System.Drawing.Size(423, 382);
            this.pcImagen.TabIndex = 7;
            this.pcImagen.TabStop = false;
            this.pcImagen.Click += new System.EventHandler(this.pcImagen_Click);
            // 
            // btnSubir
            // 
            this.btnSubir.BackColor = System.Drawing.Color.Khaki;
            this.btnSubir.Location = new System.Drawing.Point(1106, 435);
            this.btnSubir.Name = "btnSubir";
            this.btnSubir.Size = new System.Drawing.Size(133, 47);
            this.btnSubir.TabIndex = 14;
            this.btnSubir.Text = "Subir imagen";
            this.btnSubir.UseVisualStyleBackColor = false;
            this.btnSubir.Click += new System.EventHandler(this.btnSubir_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // btnAnterior
            // 
            this.btnAnterior.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnAnterior.Location = new System.Drawing.Point(951, 220);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.Size = new System.Drawing.Size(37, 40);
            this.btnAnterior.TabIndex = 15;
            this.btnAnterior.Text = "<";
            this.btnAnterior.UseVisualStyleBackColor = false;
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
            // 
            // btnSiguiente
            // 
            this.btnSiguiente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnSiguiente.Location = new System.Drawing.Point(1337, 220);
            this.btnSiguiente.Name = "btnSiguiente";
            this.btnSiguiente.Size = new System.Drawing.Size(37, 40);
            this.btnSiguiente.TabIndex = 16;
            this.btnSiguiente.Text = ">";
            this.btnSiguiente.UseVisualStyleBackColor = false;
            this.btnSiguiente.Click += new System.EventHandler(this.btnSiguiente_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.archivoToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1386, 33);
            this.menuStrip1.TabIndex = 17;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            this.archivoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.importarCalendarioToolStripMenuItem,
            this.exportarCalendarioToolStripMenuItem});
            this.archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            this.archivoToolStripMenuItem.Size = new System.Drawing.Size(88, 29);
            this.archivoToolStripMenuItem.Text = "Archivo";
            // 
            // importarCalendarioToolStripMenuItem
            // 
            this.importarCalendarioToolStripMenuItem.Name = "importarCalendarioToolStripMenuItem";
            this.importarCalendarioToolStripMenuItem.Size = new System.Drawing.Size(273, 34);
            this.importarCalendarioToolStripMenuItem.Text = "Importar Calendario";
            this.importarCalendarioToolStripMenuItem.Click += new System.EventHandler(this.importarCalendarioToolStripMenuItem_Click);
            // 
            // exportarCalendarioToolStripMenuItem
            // 
            this.exportarCalendarioToolStripMenuItem.Name = "exportarCalendarioToolStripMenuItem";
            this.exportarCalendarioToolStripMenuItem.Size = new System.Drawing.Size(273, 34);
            this.exportarCalendarioToolStripMenuItem.Text = "Exportar Calendario";
            this.exportarCalendarioToolStripMenuItem.Click += new System.EventHandler(this.exportarCalendarioToolStripMenuItem_Click);
            // 
            // mcReservas
            // 
            this.mcReservas.Location = new System.Drawing.Point(592, 123);
            this.mcReservas.Name = "mcReservas";
            this.mcReservas.TabIndex = 18;
            this.mcReservas.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.mcReservas_DateChanged);
            // 
            // lblHabitacion
            // 
            this.lblHabitacion.AutoSize = true;
            this.lblHabitacion.Location = new System.Drawing.Point(656, 71);
            this.lblHabitacion.Name = "lblHabitacion";
            this.lblHabitacion.Size = new System.Drawing.Size(85, 20);
            this.lblHabitacion.TabIndex = 20;
            this.lblHabitacion.Text = "Habitacion";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(747, 65);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(60, 28);
            this.comboBox1.TabIndex = 21;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // VerPropiedadForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1386, 487);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.lblHabitacion);
            this.Controls.Add(this.mcReservas);
            this.Controls.Add(this.btnSiguiente);
            this.Controls.Add(this.btnAnterior);
            this.Controls.Add(this.btnSubir);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.pcImagen);
            this.Controls.Add(this.gbHabitaciones);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gbPropiedad);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "VerPropiedadForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ver Propiedad";
            this.Load += new System.EventHandler(this.VerPropiedadForm_Load);
            this.gbPropiedad.ResumeLayout(false);
            this.gbPropiedad.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.gbHabitaciones.ResumeLayout(false);
            this.gbHabitaciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcImagen)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox gbPropiedad;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox gbHabitaciones;
        private System.Windows.Forms.ListBox lbHabitaciones;
        private System.Windows.Forms.PictureBox pcImagen;
        public System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblPlazo;
        private System.Windows.Forms.Label lblCapacidad;
        private System.Windows.Forms.Label lblMin;
        private System.Windows.Forms.Label lblCap;
        private System.Windows.Forms.Label lblValor;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ListBox lbServicios;
        private System.Windows.Forms.Button btnSubir;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Button btnSiguiente;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem archivoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importarCalendarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportarCalendarioToolStripMenuItem;
        private System.Windows.Forms.MonthCalendar mcReservas;
        private System.Windows.Forms.Label lblHabitacion;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}