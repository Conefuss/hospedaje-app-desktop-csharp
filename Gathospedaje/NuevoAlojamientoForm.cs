using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gathospedaje
{
    public partial class NuevoAlojamientoForm : Form
    {
        Propiedad propiedadAux;

        int hNumero, cNumero, cFNumero;
        string hNombre, cNombre, cFNombre;
        string hDireccion, cDireccion, cFDireccion;
        double hValor, cValor, cFValor;
        bool hCochera, cCochera, cFCochera;
        bool hPileta, cPileta, cFPileta;
        bool hWifi, cWifi, cFWifi;
        bool hLimpieza, cLimpieza, cFLimpieza;

        private void cbHWifi_CheckedChanged(object sender, EventArgs e)
        {
            hWifi = cbHWifi.Checked;
        }

        private void cbHLimpieza_CheckedChanged(object sender, EventArgs e)
        {
            hLimpieza = cbHLimpieza.Checked;
        }

        private void cbhDesayuno_CheckedChanged(object sender, EventArgs e)
        {
            hDesayuno = cbhDesayuno.Checked;
        }

        private void cbHMascotas_CheckedChanged(object sender, EventArgs e)
        {
            hMascotas = cbHMascotas.Checked;
        }

        private void cbHPileta_CheckedChanged(object sender, EventArgs e)
        {
            hPileta = cbHPileta.Checked;
        }

        private void cbHCochera_CheckedChanged(object sender, EventArgs e)
        {
            hCochera = cbHCochera.Checked;
        }

        private void tbCNro_TextChanged(object sender, EventArgs e)
        {
            cNumero = Convert.ToInt32(tbCNro.Text);
            ActivarBotonGuardar();
        }

        private void tbCNombre_TextChanged(object sender, EventArgs e)
        {
            cNombre = tbCNombre.Text;
            ActivarBotonGuardar();
        }

        private void tbCDireccion_TextChanged(object sender, EventArgs e)
        {
            cDireccion = tbCDireccion.Text;
            ActivarBotonGuardar();
        }

        private void nudCCapacidad_ValueChanged(object sender, EventArgs e)
        {
            cCapacidad = Convert.ToInt32(nudCCapacidad.Value);
            ActivarBotonGuardar();
        }

        bool hDesayuno, cDesayuno, cFDesayuno;

        private void tbCValor_TextChanged(object sender, EventArgs e)
        {
            cValor = Convert.ToDouble(tbCValor.Text);
            ActivarBotonGuardar();
        }

        private void cbCCochera_CheckedChanged(object sender, EventArgs e)
        {
            cCochera = cbCCochera.Checked;
        }

        private void cbCPileta_CheckedChanged(object sender, EventArgs e)
        {
            cPileta = cbCPileta.Checked;
        }

        private void cbCWifi_CheckedChanged(object sender, EventArgs e)
        {
            cWifi = cbCWifi.Checked;
        }

        private void cbCLimpieza_CheckedChanged(object sender, EventArgs e)
        {
            cLimpieza = cbCLimpieza.Checked;
        }

        private void cbCDesayuno_CheckedChanged(object sender, EventArgs e)
        {
            cDesayuno = cbCDesayuno.Checked;
        }

        private void cbCMascotas_CheckedChanged(object sender, EventArgs e)
        {
            cMascotas = cbCMascotas.Checked;
        }

        private void tbCFNro_TextChanged(object sender, EventArgs e)
        {
            cFNumero = Convert.ToInt32(tbCFNro.Text);
            ActivarBotonGuardar();
        }

        private void tbCFNombre_TextChanged(object sender, EventArgs e)
        {
            cFNombre = tbCFNombre.Text;
            ActivarBotonGuardar();
        }

        private void tbCFDireccion_TextChanged(object sender, EventArgs e)
        {
            cFDireccion = tbCFDireccion.Text;
            ActivarBotonGuardar();
        }

        private void nudCFCapacidad_ValueChanged(object sender, EventArgs e)
        {
            cFCapacidad = Convert.ToInt32(nudCFCapacidad.Value);
            ActivarBotonGuardar();
        }

        private void tbCFValor_TextChanged(object sender, EventArgs e)
        {
            cFValor = Convert.ToDouble(tbCFValor.Text);
            ActivarBotonGuardar();
        }

        private void cbCFCochera_CheckedChanged(object sender, EventArgs e)
        {
            cFCochera = cbCFCochera.Checked;
        }

        private void cbCFPileta_CheckedChanged(object sender, EventArgs e)
        {
            cFPileta = cbCFPileta.Checked;
        }

        private void cbCFWifi_CheckedChanged(object sender, EventArgs e)
        {
            cFWifi = cbCFWifi.Checked;
        }

        private void cbCFLimpieza_CheckedChanged(object sender, EventArgs e)
        {
            cFLimpieza = cbCFLimpieza.Checked;
        }

        private void cbCFDesayuno_CheckedChanged(object sender, EventArgs e)
        {
            cFDesayuno = cbCFDesayuno.Checked;
        }

        private void cbCFMascotas_CheckedChanged(object sender, EventArgs e)
        {
            cFMascotas = cbCFMascotas.Checked;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            switch (tcPropiedades.SelectedIndex)
            {
                case 0:
                    {
                        tbHNombre.Clear();
                        tbHNro.Clear();
                        tbHDireccion.Clear();
                        tbValor.Clear();
                        nudEstrellas.Value = 0;
                        cbHCochera.Checked = false;
                        cbHPileta.Checked = false;
                        cbHWifi.Checked = false;
                        cbHLimpieza.Checked = false;
                        cbhDesayuno.Checked = false;
                        cbHMascotas.Checked = false;
                        btnAgregarHabitacion.Enabled = false;
                        btnGuardar.Enabled = false;
                    }
                    break;
                case 1:
                    {
                        tbCNombre.Clear();
                        tbCDireccion.Clear();
                        tbCNro.Clear();
                        nudCCapacidad.Value = 0;
                        tbCValor.Clear();
                        nudCPlazo.Value = 0;
                        cbCCochera.Checked = false;
                        cbCPileta.Checked = false;
                        cbCWifi.Checked = false;
                        cbCLimpieza.Checked = false;
                        cbCDesayuno.Checked = false;
                        cbCMascotas.Checked = false;
                        btnGuardar.Enabled = false;
                    }
                    break;
                case 2:
                    {
                        tbCFNombre.Clear();
                        tbCFDireccion.Clear();
                        tbCFNro.Clear();
                        nudCFCapacidad.Value = 0;
                        tbCFValor.Clear();
                        cbCFCochera.Checked = false;
                        cbCFPileta.Checked = false;
                        cbCFWifi.Checked = false;
                        cbCFLimpieza.Checked = false;
                        cbCFDesayuno.Checked = false;
                        cbCFMascotas.Checked = false;
                        btnGuardar.Enabled = false;
                    }
                    break;
            }
        }

        private void nudCPlazo_ValueChanged(object sender, EventArgs e)
        {
            cPlazo = Convert.ToInt32(nudCPlazo.Value);
            ActivarBotonGuardar();
        }

        private void tcPropiedades_SelectedIndexChanged(object sender, EventArgs e)
        {
            CambiarIndice();
        }

        private void CambiarIndice()
        {
            int tipo = -1;
            if (propiedadAux != null)
            {
                if (propiedadAux is Hotel) tipo = 0;
                if (propiedadAux is Casa) tipo = 1;
                if (propiedadAux is CasaFinDeSemana) tipo = 2;
                tcPropiedades.SelectedIndex = tipo;
            }
        }

        private void cbHabitaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

    

        private void tbCPlazo_TextChanged(object sender, EventArgs e)
        {

        }

        bool hMascotas, cMascotas, cFMascotas;
        int hEstrellas, hHabitaciones;
        int cCapacidad, cFCapacidad, cPlazo;

        public Propiedad PropiedadAux { get => propiedadAux; set => propiedadAux = value; }

        public NuevoAlojamientoForm(Propiedad prop)
        {
            InitializeComponent();
            PropiedadAux = prop;
            btnGuardar.Enabled = true;

            if (PropiedadAux is Hotel)
            {
                tbHNro.Text = PropiedadAux.Numero.ToString();
                tbHNro.ReadOnly = true;

                tbHNombre.Text = PropiedadAux.Nombre;
                tbHDireccion.Text = PropiedadAux.Direccion;
                tbValor.Text = PropiedadAux.Valor.ToString();
                nudEstrellas.Value = ((Hotel)PropiedadAux).Estrellas;
                cbHCochera.Checked = PropiedadAux.Cochera;
                cbHPileta.Checked = PropiedadAux.Pileta;
                cbHWifi.Checked = PropiedadAux.Wifi;
                cbHLimpieza.Checked = PropiedadAux.ServicioLimpieza;
                cbhDesayuno.Checked = PropiedadAux.Desayuno;
                cbHMascotas.Checked = PropiedadAux.Mascotas;

                foreach (Habitacion h in ((Hotel)prop).Habitaciones)
                {
                    cbHabitaciones.Items.Add(h.Numero);
                }


            }
            if (PropiedadAux is Casa)
            {
                if (PropiedadAux is CasaFinDeSemana)
                {

                    tbCFNro.Text = PropiedadAux.Numero.ToString();
                    tbCFNro.ReadOnly = true;
                    tbCFNombre.Text = PropiedadAux.Nombre;
                    tbCFDireccion.Text = PropiedadAux.Direccion;
                    tbCFValor.Text = PropiedadAux.Valor.ToString();
                    cbCFCochera.Checked = PropiedadAux.Cochera;
                    cbCFPileta.Checked = PropiedadAux.Pileta;
                    cbCFWifi.Checked = PropiedadAux.Wifi;
                    cbCFLimpieza.Checked = PropiedadAux.ServicioLimpieza;
                    cbCFDesayuno.Checked = PropiedadAux.Desayuno;
                    cbCFMascotas.Checked = PropiedadAux.Mascotas;
                    nudCFCapacidad.Value = ((Casa)PropiedadAux).Capacidad;

                }
                else
                {

                    tbCNro.Text = PropiedadAux.Numero.ToString();
                    tbCNro.ReadOnly = true;
                    tbCNombre.Text = PropiedadAux.Nombre;
                    tbCDireccion.Text = PropiedadAux.Direccion;
                    tbCValor.Text = PropiedadAux.Valor.ToString();
                    cbCCochera.Checked = PropiedadAux.Cochera;
                    cbCPileta.Checked = PropiedadAux.Pileta;
                    cbCWifi.Checked = PropiedadAux.Wifi;
                    cbCLimpieza.Checked = PropiedadAux.ServicioLimpieza;
                    cbCDesayuno.Checked = PropiedadAux.Desayuno;
                    cbCMascotas.Checked = PropiedadAux.Mascotas;
                    nudCCapacidad.Value = ((Casa)PropiedadAux).Capacidad;
                    nudCPlazo.Value = ((Casa)PropiedadAux).PlazoMinimo;
                }
            }

        }
        public NuevoAlojamientoForm()
        {
            InitializeComponent();
        }


        private void NuevoAlojamientoForm_Load(object sender, EventArgs e)
        {
            CambiarIndice();
        }

        private void brnGuardar_Click(object sender, EventArgs e)
        {
            switch (tcPropiedades.SelectedIndex)
            {
                case 0:
                    {

                        propiedadAux = new Hotel(hNombre, hDireccion, hNumero, hCochera, hPileta, hWifi, hLimpieza, hDesayuno, hMascotas, hValor, hEstrellas);
                    }
                    break;
                case 1:
                    {
                        propiedadAux = new Casa(cNombre, cDireccion, cNumero, cCochera, cPileta, cWifi, cLimpieza, cDesayuno, cMascotas, cValor, cCapacidad, cPlazo);
                    }
                    break;
                case 2:
                    {
                        propiedadAux = new CasaFinDeSemana(cFNombre, cFDireccion, cFNumero, cFCochera, cFPileta, cFWifi, cFLimpieza, cFDesayuno, cFMascotas, cFValor, cFCapacidad, 3);
                    }
                    break;
            }
        }

        private void btnAgregarHabitacion_Click(object sender, EventArgs e)
        {
            HabitacionForm habitacion = new HabitacionForm();
            if (habitacion.ShowDialog() == DialogResult.OK)
            {
                ((Hotel)propiedadAux).AgregarHabitacion(habitacion.Num, habitacion.Capacidad);
            }
        }

        private void tbHNro_TextChanged(object sender, EventArgs e)
        {
            //NO SE QUE TOQUE ANTES DECIA otehNumero
            hNumero = Convert.ToInt32(tbHNro.Text);
            ActivarBotonHabitaciones();
            ActivarBotonGuardar();
        }

        private void tbHNombre_TextChanged(object sender, EventArgs e)
        {
            hNombre = tbHNombre.Text;
            ActivarBotonHabitaciones();
            ActivarBotonGuardar();

        }

        private void tbHDireccion_TextChanged(object sender, EventArgs e)
        {
            hDireccion = tbHDireccion.Text;
            ActivarBotonHabitaciones();
            ActivarBotonGuardar();

        }

        private void nudHHabitaciones_ValueChanged(object sender, EventArgs e)
        {


        }

        private void nudEstrellas_ValueChanged(object sender, EventArgs e)
        {
            hEstrellas = Convert.ToInt32(nudEstrellas.Value);
            ActivarBotonHabitaciones();
            ActivarBotonGuardar();
        }

        private void tbValor_TextChanged(object sender, EventArgs e)
        {
            try
            {
                hValor = Convert.ToInt32(tbValor.Text);
                ActivarBotonHabitaciones();
                ActivarBotonGuardar();
            }
            catch { }
        }

        void ActivarBotonHabitaciones()
        {
            if (tbHNro.Text != "" && tbHNombre.Text != "" && tbHDireccion.Text != "" && tbValor.Text != "" && nudEstrellas.Value != 0)
            {
                btnAgregarHabitacion.Enabled = true;
            }

        }

        void ActivarBotonGuardar()
        {
            switch (tcPropiedades.SelectedIndex)
            {
                case 0:
                    {
                        if (tbHNro.Text != "" && tbHNombre.Text != "" && tbHDireccion.Text != "" && tbValor.Text != "" && nudEstrellas.Value != 0)
                        {
                            btnGuardar.Enabled = true;
                        }
                    }
                    break;
                case 1:
                    {
                        if (tbCNro.Text != "" && tbCNombre.Text != "" && tbCDireccion.Text != "" && tbCValor.Text != "" && nudCCapacidad.Value != 0 && nudCPlazo.Value != 0)
                        {
                            btnGuardar.Enabled = true;
                        }

                    }
                    break;
                case 2:
                    {
                        if (tbCFNro.Text != "" && tbCFNombre.Text != "" && tbCFDireccion.Text != "" && tbCFValor.Text != "" && nudCFCapacidad.Value != 0)
                        {
                            btnGuardar.Enabled = true;
                        }
                    }
                    break;

            }

        }


    }
}
