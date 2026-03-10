using Gathospedaje.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;

namespace Gathospedaje
{
    public partial class VerPropiedadForm : Form
    {
        bool importado;
        Propiedad propiedadAuxiliar;
        int indice;
        List<Reserva> reservas;
        public VerPropiedadForm(Propiedad prop, List<Reserva> reservas)
        {

            propiedadAuxiliar = prop;
            this.reservas = reservas;
            InitializeComponent();


        }

        private void gbPropiedad_Enter(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {

        }

        private void VerPropiedadForm_Load(object sender, EventArgs e)
        {
            importado = false;
            this.Text = propiedadAuxiliar.Nombre;

            lblNumero.Text = propiedadAuxiliar.Numero.ToString();
            lblNombre.Text = propiedadAuxiliar.Nombre;
            lblDireccion.Text = propiedadAuxiliar.Direccion;
            lblValor.Text = propiedadAuxiliar.Valor.ToString();


            if (propiedadAuxiliar is Hotel)
            {
                pictureBox1.Visible = true;
                lblTipo.Text = "Hotel";
                switch (((Hotel)propiedadAuxiliar).Estrellas)
                {

                    case 2:
                        {
                            pictureBox1.Image = Resources._2_estrellas;
                        }
                        break;
                    case 3:
                        {
                            pictureBox1.Image = Resources._3_estrellas;
                        }
                        break;

                }


                gbHabitaciones.Visible = true;
                lbHabitaciones.Visible = true;
                foreach (Habitacion h in ((Hotel)propiedadAuxiliar).Habitaciones)
                {
                    lbHabitaciones.Items.Add(h.ToString());
                }
            }
            if (propiedadAuxiliar is Casa)
            {
                gbHabitaciones.Text = "Detalles";
                gbHabitaciones.Visible = true;
                lblCap.Visible = true;
                lblCapacidad.Text = ((Casa)propiedadAuxiliar).Capacidad.ToString() + " personas";
                lblCapacidad.Visible = true;
                lblMin.Visible = true;

                if (propiedadAuxiliar is CasaFinDeSemana)
                {
                    lblTipo.Text = "Casa Fin de Semana";
                    lblPlazo.Text = "3 días";
                }
                else
                {
                    lblTipo.Text = "Casa Temporal";
                    lblPlazo.Text = ((Casa)propiedadAuxiliar).PlazoMinimo.ToString() + " días";

                }

            }
            if (propiedadAuxiliar.Imagenes.Count != 0)
            {
                indice = 1;
                pcImagen.BackgroundImage = Image.FromFile(propiedadAuxiliar.Imagenes[0]);
            }
            else
            {
                indice = 0;
            }

            if (propiedadAuxiliar.Cochera)
            {
                lbServicios.Items.Add("Cochera");
            }
            if (propiedadAuxiliar.Pileta)
            {
                lbServicios.Items.Add("Pileta");
            }
            if (propiedadAuxiliar.Wifi)
            {
                lbServicios.Items.Add("Wifi");
            }
            if (propiedadAuxiliar.ServicioLimpieza)
            {
                lbServicios.Items.Add("Limpieza");
            }
            if (propiedadAuxiliar.Desayuno)
            {
                lbServicios.Items.Add("Desayuno");
            }
            if (propiedadAuxiliar.Mascotas)
            {
                lbServicios.Items.Add("Mascotas");
            }


            if (propiedadAuxiliar is Casa)
            {
                comboBox1.Visible = false;
                lbHabitaciones.Visible = false;
                CompletarCalendario();
            }
            else if (propiedadAuxiliar is Hotel)
            {
                List<int> cb = new List<int>();
                if (((Hotel)propiedadAuxiliar).Habitaciones.Count > 0)
                {
                    foreach (Habitacion h in ((Hotel)propiedadAuxiliar).Habitaciones)
                    {
                        if (!cb.Contains(h.Numero))
                        {
                            comboBox1.Items.Add(h.Numero);
                        }
                    }
                }
            }



        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pcImagen_Click(object sender, EventArgs e)
        {

        }

        private void gbHabitaciones_Enter(object sender, EventArgs e)
        {

        }

        private void btnSubir_Click(object sender, EventArgs e)
        {
            try
            {
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string file = openFileDialog1.FileName;
                    propiedadAuxiliar.AgregarImagen(file);
                    pcImagen.BackgroundImage = Image.FromFile(file);
                    indice = propiedadAuxiliar.Imagenes.Count;
                }
            }
            catch (LimiteAlcanzadoException ee)
            {
                MessageBox.Show(ee.Message);
            }
            finally
            { }
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            switch (indice)
            {
                case 0:
                    { }
                    break;
                case 1:
                    { }
                    break;
                case 2:
                    {
                        pcImagen.BackgroundImage = Image.FromFile(propiedadAuxiliar.Imagenes[0]);
                        indice--;
                    }
                    break;
                case 3:
                    {
                        pcImagen.BackgroundImage = Image.FromFile(propiedadAuxiliar.Imagenes[1]);
                        indice--;
                    }
                    break;
                default:
                    { }
                    break;
            }
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            int cantidad = propiedadAuxiliar.Imagenes.Count;
            switch (indice)
            {
                case 0:
                    {

                    }
                    break;
                case 1:
                    {
                        if (cantidad > 1)
                        {
                            pcImagen.BackgroundImage = Image.FromFile(propiedadAuxiliar.Imagenes[1]);
                            indice++;
                        }
                    }
                    break;
                case 2:
                    {
                        if (cantidad > 2)
                        {
                            pcImagen.BackgroundImage = Image.FromFile(propiedadAuxiliar.Imagenes[2]);
                            indice++;
                        }
                    }
                    break;

                default:
                    { }
                    break;
            }
        }

        private void lblCap_Click(object sender, EventArgs e)
        {

        }

        private void exportarCalendarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            List<string> calendario = new List<string>();
            foreach (Reserva r in reservas)
            {
                if (r.Propiedad.Numero == propiedadAuxiliar.Numero)
                {
                    if (propiedadAuxiliar is Casa)
                    {
                        calendario.Add(r.NroReserva + ";" + r.CheckIn.ToString() + ";" + r.CheckOut.ToString());
                    }
                    else if (propiedadAuxiliar is Hotel)
                    {
                        calendario.Add(r.NroReserva + ";" + r.Habitacion + ";" + r.CheckIn.ToString() + ";" + r.CheckOut.ToString());
                    }
                }
            }

            //string path = Application.StartupPath;
            //string pathCompleto = Path.Combine(path, $"{propiedadAuxiliar.Numero}.csv");
            string rutaAux = $"C:\\Users\\Aixa\\Desktop\\{propiedadAuxiliar.Numero}.csv";

            FileStream fs = null;
            StreamWriter sw = null;

            try
            {
                fs = new FileStream(rutaAux, FileMode.OpenOrCreate, FileAccess.Write);
                sw = new StreamWriter(fs);

                foreach (string s in calendario)
                {
                    sw.WriteLine(s);
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (fs != null)
                {
                    sw.Dispose();
                    fs.Close();
                }
            }
        }

        private void importarCalendarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string nombre = openFileDialog1.FileName;
                FileStream archivo = new FileStream(nombre, FileMode.Open, FileAccess.Read);
                ImportarCalendario(archivo);
            }
        }

        public void ImportarCalendario(FileStream fs)
        {

            StreamReader archivo = new StreamReader(fs);
            try
            {
                if (propiedadAuxiliar is Hotel)
                {
                    foreach (Habitacion h in ((Hotel)propiedadAuxiliar).Habitaciones)
                    {
                        h.CalendarioReservas.Clear();
                    }
                    while (!archivo.EndOfStream)
                    {
                        string informacion = archivo.ReadLine();
                        string[] datos = informacion.Split(';');


                        int nro = Convert.ToInt32(datos[0]);

                        int hab = Convert.ToInt32(datos[1]);
                        DateTime ci = Convert.ToDateTime(datos[2]);
                        DateTime co = Convert.ToDateTime(datos[3]);
                        DateTime aux = ci;
                        int indice = ((Hotel)propiedadAuxiliar).BuscarHabitacion(hab);

                        while (aux.ToShortDateString() != co.ToShortDateString())
                        {
                            ((Hotel)propiedadAuxiliar).Habitaciones[indice].CalendarioReservas.Add(aux);
                            aux = aux.AddDays(1);
                        }
                            ((Hotel)propiedadAuxiliar).Habitaciones[indice].CalendarioReservas.Add(aux);


                    }
                }
                else
                {
                    ((Casa)propiedadAuxiliar).CalendarioReservas.Clear();


                    while (!archivo.EndOfStream)
                    {
                        string informacion = archivo.ReadLine();
                        string[] datos = informacion.Split(';');


                        int nro = Convert.ToInt32(datos[0]);
                        DateTime ci = Convert.ToDateTime(datos[1]);
                        DateTime co = Convert.ToDateTime(datos[2]);
                        DateTime aux = ci;

                        while (aux.ToShortDateString() != co.ToShortDateString())
                        {
                            ((Casa)propiedadAuxiliar).CalendarioReservas.Add(aux);
                            aux = aux.AddDays(1);
                        }
                        ((Casa)propiedadAuxiliar).CalendarioReservas.Add(aux);
                    }
                    CompletarCalendario();

                }
            
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            finally
            {
                archivo.Close();
            }
        }

        private void cbHab_SelectedIndexChanged(object sender, EventArgs e)
        {





        }

        private void mcReservas_DateChanged(object sender, DateRangeEventArgs e)
        {


        }

        public void CompletarCalendario()
        {


            mcReservas.BoldedDates = ((Casa)propiedadAuxiliar).CalendarioReservas.ToArray();

            /*else if (propiedadAuxiliar is Hotel)
            {
                if (((Hotel)propiedadAuxiliar).Habitaciones.Count > 0)
                {
                    foreach (Habitacion h in ((Hotel)propiedadAuxiliar).Habitaciones)
                    {
                        cbHabitaciones.Items.Add(h.Numero);

                    }
                    int hab = Convert.ToInt32(cbHabitaciones.Text);
                    int indice = ((Hotel)propiedadAuxiliar).BuscarHabitacion(hab);

                    mcReservas.BoldedDates = ((Hotel)propiedadAuxiliar).Habitaciones[indice].CalendarioReservas.ToArray();
                }
                
            }*/
        }

        public void CompletarCalendario(int hab, int indice)
        {

            if (((Hotel)propiedadAuxiliar).Habitaciones.Count > 0)
            {
                foreach (Habitacion h in ((Hotel)propiedadAuxiliar).Habitaciones)
                {
                    comboBox1.Items.Add(h.Numero);

                }


                mcReservas.BoldedDates = ((Hotel)propiedadAuxiliar).Habitaciones[indice].CalendarioReservas.ToArray();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            int hab = Convert.ToInt32(comboBox1.Text);
            int indice = ((Hotel)propiedadAuxiliar).BuscarHabitacion(hab);

            CompletarCalendario(hab, indice);

        }
    }
}
