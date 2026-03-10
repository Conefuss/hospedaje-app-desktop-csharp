namespace Gathospedaje
{
    partial class ReservaForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReservaForm));
            this.gbReservar = new System.Windows.Forms.GroupBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.lblValor = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbCuil = new System.Windows.Forms.ComboBox();
            this.cbHabitaciones = new System.Windows.Forms.ComboBox();
            this.lblNumero = new System.Windows.Forms.Label();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblHabitacion = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.mcReservas = new System.Windows.Forms.MonthCalendar();
            this.dtpCO = new System.Windows.Forms.DateTimePicker();
            this.dtpCI = new System.Windows.Forms.DateTimePicker();
            this.lblCO = new System.Windows.Forms.Label();
            this.lblCI = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.nudCant = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.lblDire = new System.Windows.Forms.Label();
            this.lblNro = new System.Windows.Forms.Label();
            this.lblNombreP = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gbReservar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCant)).BeginInit();
            this.SuspendLayout();
            // 
            // gbReservar
            // 
            this.gbReservar.Controls.Add(this.btnCalcular);
            this.gbReservar.Controls.Add(this.lblValor);
            this.gbReservar.Controls.Add(this.label4);
            this.gbReservar.Controls.Add(this.label3);
            this.gbReservar.Controls.Add(this.cbCuil);
            this.gbReservar.Controls.Add(this.cbHabitaciones);
            this.gbReservar.Controls.Add(this.lblNumero);
            this.gbReservar.Controls.Add(this.lblDireccion);
            this.gbReservar.Controls.Add(this.lblNombre);
            this.gbReservar.Controls.Add(this.lblHabitacion);
            this.gbReservar.Controls.Add(this.btnCancelar);
            this.gbReservar.Controls.Add(this.btnAceptar);
            this.gbReservar.Controls.Add(this.mcReservas);
            this.gbReservar.Controls.Add(this.dtpCO);
            this.gbReservar.Controls.Add(this.dtpCI);
            this.gbReservar.Controls.Add(this.lblCO);
            this.gbReservar.Controls.Add(this.lblCI);
            this.gbReservar.Controls.Add(this.lblFecha);
            this.gbReservar.Controls.Add(this.nudCant);
            this.gbReservar.Controls.Add(this.label2);
            this.gbReservar.Controls.Add(this.lblDire);
            this.gbReservar.Controls.Add(this.lblNro);
            this.gbReservar.Controls.Add(this.lblNombreP);
            this.gbReservar.Controls.Add(this.label1);
            this.gbReservar.Location = new System.Drawing.Point(14, 12);
            this.gbReservar.Name = "gbReservar";
            this.gbReservar.Size = new System.Drawing.Size(1114, 425);
            this.gbReservar.TabIndex = 0;
            this.gbReservar.TabStop = false;
            this.gbReservar.Enter += new System.EventHandler(this.gbReservar_Enter);
            // 
            // btnCalcular
            // 
            this.btnCalcular.BackColor = System.Drawing.Color.Khaki;
            this.btnCalcular.Location = new System.Drawing.Point(19, 361);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(121, 43);
            this.btnCalcular.TabIndex = 25;
            this.btnCalcular.Text = "Calcular Total";
            this.btnCalcular.UseVisualStyleBackColor = false;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // lblValor
            // 
            this.lblValor.AutoSize = true;
            this.lblValor.Location = new System.Drawing.Point(178, 309);
            this.lblValor.Name = "lblValor";
            this.lblValor.Size = new System.Drawing.Size(51, 20);
            this.lblValor.TabIndex = 24;
            this.lblValor.Text = "label5";
            this.lblValor.Click += new System.EventHandler(this.lblValor_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 309);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 20);
            this.label4.TabIndex = 23;
            this.label4.Text = "Valor base";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 195);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 20);
            this.label3.TabIndex = 22;
            this.label3.Text = "Propiedad nro";
            // 
            // cbCuil
            // 
            this.cbCuil.FormattingEnabled = true;
            this.cbCuil.Location = new System.Drawing.Point(182, 39);
            this.cbCuil.Name = "cbCuil";
            this.cbCuil.Size = new System.Drawing.Size(121, 28);
            this.cbCuil.TabIndex = 21;
            this.cbCuil.SelectedIndexChanged += new System.EventHandler(this.cbCuil_SelectedIndexChanged);
            // 
            // cbHabitaciones
            // 
            this.cbHabitaciones.FormattingEnabled = true;
            this.cbHabitaciones.Location = new System.Drawing.Point(182, 149);
            this.cbHabitaciones.Name = "cbHabitaciones";
            this.cbHabitaciones.Size = new System.Drawing.Size(121, 28);
            this.cbHabitaciones.TabIndex = 20;
            this.cbHabitaciones.Visible = false;
            this.cbHabitaciones.SelectedIndexChanged += new System.EventHandler(this.cbHabitaciones_SelectedIndexChanged);
            // 
            // lblNumero
            // 
            this.lblNumero.AutoSize = true;
            this.lblNumero.Location = new System.Drawing.Point(183, 195);
            this.lblNumero.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(0, 20);
            this.lblNumero.TabIndex = 19;
            // 
            // lblDireccion
            // 
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Location = new System.Drawing.Point(183, 120);
            this.lblDireccion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Size = new System.Drawing.Size(0, 20);
            this.lblDireccion.TabIndex = 18;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(183, 83);
            this.lblNombre.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(0, 20);
            this.lblNombre.TabIndex = 17;
            // 
            // lblHabitacion
            // 
            this.lblHabitacion.AutoSize = true;
            this.lblHabitacion.Location = new System.Drawing.Point(15, 157);
            this.lblHabitacion.Name = "lblHabitacion";
            this.lblHabitacion.Size = new System.Drawing.Size(85, 20);
            this.lblHabitacion.TabIndex = 15;
            this.lblHabitacion.Text = "Habitacion";
            this.lblHabitacion.Visible = false;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.IndianRed;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(751, 365);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(99, 43);
            this.btnCancelar.TabIndex = 14;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnAceptar
            // 
            this.btnAceptar.BackColor = System.Drawing.Color.PaleGreen;
            this.btnAceptar.Location = new System.Drawing.Point(266, 362);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(116, 42);
            this.btnAceptar.TabIndex = 13;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = false;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // mcReservas
            // 
            this.mcReservas.Location = new System.Drawing.Point(751, 76);
            this.mcReservas.Name = "mcReservas";
            this.mcReservas.TabIndex = 12;
            this.mcReservas.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.mcReservas_DateChanged);
            // 
            // dtpCO
            // 
            this.dtpCO.Location = new System.Drawing.Point(182, 266);
            this.dtpCO.Name = "dtpCO";
            this.dtpCO.Size = new System.Drawing.Size(200, 26);
            this.dtpCO.TabIndex = 11;
            // 
            // dtpCI
            // 
            this.dtpCI.Location = new System.Drawing.Point(182, 227);
            this.dtpCI.Name = "dtpCI";
            this.dtpCI.Size = new System.Drawing.Size(200, 26);
            this.dtpCI.TabIndex = 10;
            this.dtpCI.ValueChanged += new System.EventHandler(this.dtpCI_ValueChanged);
            // 
            // lblCO
            // 
            this.lblCO.AutoSize = true;
            this.lblCO.Location = new System.Drawing.Point(15, 272);
            this.lblCO.Name = "lblCO";
            this.lblCO.Size = new System.Drawing.Size(129, 20);
            this.lblCO.TabIndex = 9;
            this.lblCO.Text = "Fecha CheckOut";
            this.lblCO.Click += new System.EventHandler(this.lblCO_Click);
            // 
            // lblCI
            // 
            this.lblCI.AutoSize = true;
            this.lblCI.Location = new System.Drawing.Point(15, 232);
            this.lblCI.Name = "lblCI";
            this.lblCI.Size = new System.Drawing.Size(117, 20);
            this.lblCI.TabIndex = 8;
            this.lblCI.Text = "Fecha CheckIn";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(900, 376);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(155, 20);
            this.lblFecha.TabIndex = 7;
            this.lblFecha.Text = "Fecha de la Reserva";
            // 
            // nudCant
            // 
            this.nudCant.Location = new System.Drawing.Point(943, 32);
            this.nudCant.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCant.Name = "nudCant";
            this.nudCant.Size = new System.Drawing.Size(120, 26);
            this.nudCant.TabIndex = 6;
            this.nudCant.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCant.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(749, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "Cantidad de Pasajeros";
            // 
            // lblDire
            // 
            this.lblDire.AutoSize = true;
            this.lblDire.Location = new System.Drawing.Point(15, 120);
            this.lblDire.Name = "lblDire";
            this.lblDire.Size = new System.Drawing.Size(75, 20);
            this.lblDire.TabIndex = 4;
            this.lblDire.Text = "Direccion";
            // 
            // lblNro
            // 
            this.lblNro.AutoSize = true;
            this.lblNro.Location = new System.Drawing.Point(183, 195);
            this.lblNro.Name = "lblNro";
            this.lblNro.Size = new System.Drawing.Size(0, 20);
            this.lblNro.TabIndex = 3;
            // 
            // lblNombreP
            // 
            this.lblNombreP.AutoSize = true;
            this.lblNombreP.Location = new System.Drawing.Point(15, 83);
            this.lblNombreP.Name = "lblNombreP";
            this.lblNombreP.Size = new System.Drawing.Size(81, 20);
            this.lblNombreP.TabIndex = 2;
            this.lblNombreP.Text = "Propiedad";
            this.lblNombreP.Click += new System.EventHandler(this.lblNombreP_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "CUIL";
            // 
            // ReservaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1138, 449);
            this.Controls.Add(this.gbReservar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ReservaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Realizar Reserva";
            this.Load += new System.EventHandler(this.ReservaForm_Load);
            this.gbReservar.ResumeLayout(false);
            this.gbReservar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCant)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbReservar;
        private System.Windows.Forms.Label lblNro;
        private System.Windows.Forms.Label lblNombreP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDire;
        private System.Windows.Forms.NumericUpDown nudCant;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MonthCalendar mcReservas;
        private System.Windows.Forms.DateTimePicker dtpCO;
        private System.Windows.Forms.DateTimePicker dtpCI;
        private System.Windows.Forms.Label lblCO;
        private System.Windows.Forms.Label lblCI;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblHabitacion;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.ComboBox cbCuil;
        private System.Windows.Forms.ComboBox cbHabitaciones;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblValor;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnCalcular;
    }
}