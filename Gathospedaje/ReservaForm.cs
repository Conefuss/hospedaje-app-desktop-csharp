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
    public partial class ReservaForm : Form
    {
        Reserva nuevaReserva;

        Propiedad propiedadAux;
        DateTime fecha;
        int cantP;
        long cuil;
        int habitacion;
        List<Cliente> listaClientes;
        DateTime ci;
        DateTime co;

        public Reserva NuevaReserva
        {
            get { return nuevaReserva; }
        }
        public ReservaForm(Propiedad prop, List<Cliente> clientes)
        {
            InitializeComponent();
            propiedadAux = prop;
            listaClientes = clientes;

        }

        private void lblCO_Click(object sender, EventArgs e)
        {

        }

        private void gbReservar_Enter(object sender, EventArgs e)
        {

        }

        private void ReservaForm_Load(object sender, EventArgs e)
        {

            fecha = DateTime.Now;
            lblFecha.Text = fecha.ToShortDateString();
            lblNombre.Text = propiedadAux.Nombre;
            lblDireccion.Text = propiedadAux.Direccion;
            lblNro.Text = propiedadAux.Numero.ToString();
            lblValor.Text = propiedadAux.Valor.ToString();
            ci = dtpCI.Value;
            co = dtpCO.Value;
            cantP = Convert.ToInt32(nudCant.Value);
            LlenarComboBoxClientes();


            if (propiedadAux is Hotel)
            {

                lblHabitacion.Visible = true;
                cbHabitaciones.Visible = true;
                nudCant.Maximum = 3;
                LlenarComboBoxHabitaciones(1);
            }
            if (propiedadAux is Casa)
            {
                nudCant.Maximum = ((Casa)propiedadAux).Capacidad;
                PintarCalendario();
            }

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            cantP = Convert.ToInt32(nudCant.Value);

            if (propiedadAux is Hotel)
            {
                LlenarComboBoxHabitaciones(cantP);
            }
        }

        private void tbCUIL_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {

            if (!Verificacion())
            {
                return;
            }

            int indice = BuscarCliente(cuil);
            Cliente clienteAux = listaClientes[indice];
            ci = dtpCI.Value;
            co = dtpCO.Value;
            cantP = Convert.ToInt32(nudCant.Value);
            try
            {
                if (propiedadAux is Hotel)
                {
                    habitacion = Convert.ToInt32(cbHabitaciones.Text);
                    nuevaReserva = new Reserva(propiedadAux, clienteAux, cantP, fecha, ci, co, habitacion);
                }
                else
                {
                    nuevaReserva = new Reserva(propiedadAux, clienteAux, cantP, fecha, ci, co);
                }
            }
            catch (FechaNoDisponibleException ee)
            {
                MessageBox.Show("Las fechas ya estan reservadas");
            }
            finally
            {
            }

        }

        private bool Verificacion()
        {
            bool verificado = true;

            if (propiedadAux is Hotel)
            {
                if (cbHabitaciones.Text == "")
                {
                    verificado = false;
                    MessageBox.Show("Debe seleccionar una habitacion");
                }
            }

            if (cbCuil.Text == "")
            {
                verificado = false;
                MessageBox.Show("Seleccione un cliente");
            }

            return verificado;
        }

        public int BuscarCliente(long cuil)
        {
            listaClientes.Sort();
            int indice = listaClientes.BinarySearch(new Cliente(cuil));
            return indice;
        }

        private void nudHabitacion_ValueChanged(object sender, EventArgs e)
        {

        }

        private void LlenarComboBoxClientes()
        {
            foreach (Cliente c in listaClientes)
            {
                cbCuil.Items.Add(c.Cuil.ToString());
            }
        }

        private void LlenarComboBoxHabitaciones(int cap)
        {
            cbHabitaciones.Items.Clear();
            foreach (Habitacion h in ((Hotel)propiedadAux).Habitaciones)
            {
                if (h.Capacidad >= cap)
                {
                    cbHabitaciones.Items.Add(h.Numero);
                }
            }
        }

        private void LlenarComboBoxHabitaciones()
        {
            foreach (Habitacion h in ((Hotel)propiedadAux).Habitaciones)
            {
                cbHabitaciones.Items.Add(h.Numero);
            }

        }

        private void cbCuil_SelectedIndexChanged(object sender, EventArgs e)
        {
            cuil = Convert.ToInt64(cbCuil.Text);
            if (Verificacion())
            {
                btnAceptar.DialogResult = DialogResult.OK;
            }
            else
            {
                btnAceptar.DialogResult = DialogResult.None;
            }
        }

        private void cbHabitaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            habitacion = Convert.ToInt32(cbHabitaciones.Text);
            PintarCalendario();
            if (Verificacion())
            {
                btnAceptar.DialogResult = DialogResult.OK;
            }
            else
            {
                btnAceptar.DialogResult = DialogResult.None;
            }
        }

        private void lblNombreP_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            ci = dtpCI.Value;
            co = dtpCO.Value;
            int indice = BuscarCliente(cuil);

            if (indice < 0)
            {
                MessageBox.Show("Seleccione cliente");

            }
            else
            {
                Cliente clienteAux = listaClientes[indice];

                if (propiedadAux is Hotel)
                { nuevaReserva = new Reserva(propiedadAux, clienteAux, cantP, fecha, ci, co, habitacion); }
                else
                { nuevaReserva = new Reserva(propiedadAux, clienteAux, cantP, fecha, ci, co); }

                
                double total = nuevaReserva.CostoTotal;

                MessageBox.Show($"Precio total: {total}");
            }
        }

        private void lblValor_Click(object sender, EventArgs e)
        {

        }

        private void mcReservas_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void PintarCalendario()
        {
            if (propiedadAux is Casa)
            {

                mcReservas.BoldedDates = ((Casa)propiedadAux).CalendarioReservas.ToArray();
                // foreach (DateTime d in ((Casa)propiedadAux).CalendarioReservas)
                //{
                //  MessageBox.Show(d.ToString());
                // mcReservas.AddBoldedDate(d);
                //}
            }
            else
            {
                int indice = ((Hotel)propiedadAux).BuscarHabitacion(habitacion);
                mcReservas.BoldedDates = ((Hotel)propiedadAux).Habitaciones[indice].CalendarioReservas.ToArray();
                // foreach (DateTime d in ((Hotel)propiedadAux).Habitaciones[indice].CalendarioReservas)
                //{
                //  MessageBox.Show(d.ToString());
                //mcReservas.BoldedDates = d;
                //}
            }
        }

        private void dtpCI_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
