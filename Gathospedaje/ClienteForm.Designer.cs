namespace Gathospedaje
{
    partial class ClienteForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClienteForm));
            this.gbPropiedad = new System.Windows.Forms.GroupBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.tbCuil = new System.Windows.Forms.TextBox();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.btnCuil = new System.Windows.Forms.Label();
            this.btnNombre = new System.Windows.Forms.Label();
            this.dtpNacimiento = new System.Windows.Forms.DateTimePicker();
            this.gbPropiedad.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbPropiedad
            // 
            this.gbPropiedad.Controls.Add(this.btnCancelar);
            this.gbPropiedad.Controls.Add(this.dtpNacimiento);
            this.gbPropiedad.Controls.Add(this.tbCuil);
            this.gbPropiedad.Controls.Add(this.btnAceptar);
            this.gbPropiedad.Controls.Add(this.tbNombre);
            this.gbPropiedad.Controls.Add(this.btnCuil);
            this.gbPropiedad.Controls.Add(this.btnNombre);
            this.gbPropiedad.Location = new System.Drawing.Point(12, 10);
            this.gbPropiedad.Name = "gbPropiedad";
            this.gbPropiedad.Size = new System.Drawing.Size(268, 184);
            this.gbPropiedad.TabIndex = 1;
            this.gbPropiedad.TabStop = false;
            // 
            // btnCancelar
            // 
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(161, 138);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(101, 40);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnAceptar
            // 
            this.btnAceptar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnAceptar.Location = new System.Drawing.Point(6, 138);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(101, 40);
            this.btnAceptar.TabIndex = 4;
            this.btnAceptar.Text = "Aceptar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // tbCuil
            // 
            this.tbCuil.Location = new System.Drawing.Point(135, 59);
            this.tbCuil.Name = "tbCuil";
            this.tbCuil.Size = new System.Drawing.Size(100, 26);
            this.tbCuil.TabIndex = 3;
            this.tbCuil.TextChanged += new System.EventHandler(this.tbCuil_TextChanged);
            // 
            // tbNombre
            // 
            this.tbNombre.Location = new System.Drawing.Point(135, 19);
            this.tbNombre.Name = "tbNombre";
            this.tbNombre.Size = new System.Drawing.Size(100, 26);
            this.tbNombre.TabIndex = 2;
            this.tbNombre.TextChanged += new System.EventHandler(this.tbNombre_TextChanged);
            // 
            // btnCuil
            // 
            this.btnCuil.AutoSize = true;
            this.btnCuil.Location = new System.Drawing.Point(18, 65);
            this.btnCuil.Name = "btnCuil";
            this.btnCuil.Size = new System.Drawing.Size(35, 20);
            this.btnCuil.TabIndex = 1;
            this.btnCuil.Text = "Cuil";
            // 
            // btnNombre
            // 
            this.btnNombre.AutoSize = true;
            this.btnNombre.Location = new System.Drawing.Point(18, 26);
            this.btnNombre.Name = "btnNombre";
            this.btnNombre.Size = new System.Drawing.Size(65, 20);
            this.btnNombre.TabIndex = 0;
            this.btnNombre.Text = "Nombre";
            // 
            // dtpNacimiento
            // 
            this.dtpNacimiento.Location = new System.Drawing.Point(22, 91);
            this.dtpNacimiento.Name = "dtpNacimiento";
            this.dtpNacimiento.Size = new System.Drawing.Size(200, 26);
            this.dtpNacimiento.TabIndex = 6;
            // 
            // ClienteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(294, 204);
            this.Controls.Add(this.gbPropiedad);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ClienteForm";
            this.Text = "Agregar Cliente";
            this.gbPropiedad.ResumeLayout(false);
            this.gbPropiedad.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbPropiedad;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.TextBox tbCuil;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.Label btnCuil;
        private System.Windows.Forms.Label btnNombre;
        private System.Windows.Forms.DateTimePicker dtpNacimiento;
    }
}