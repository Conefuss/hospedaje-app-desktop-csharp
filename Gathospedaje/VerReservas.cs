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

namespace Gathospedaje
{
    public partial class VerReservas : Form
    {
        List<Reserva> reservas;
        //Reserva reservaAux;
        List<long> eliminados;
        bool imprimido;
        int indice;
        Reserva aux;
        List<Reserva> imprimidos;

        public List<long> Eliminados
        {
            get { return eliminados; }
        }

        public bool Imprimido { get => imprimido; set => imprimido = value; }
        public int Indice { get => indice; set => indice = value; }
        public Reserva Aux { get => aux; set => aux = value; }
        public List<Reserva> Imprimidos { get => imprimidos; set => imprimidos = value; }

        public VerReservas(Reserva reservaAux)
        {
            InitializeComponent();
           // this.reservaAux = reservaAux;
        }
        public VerReservas(List<Reserva> reservas)
        {
            InitializeComponent();
            this.reservas = reservas;
            imprimido = false;
            indice = -1;
            imprimidos = new List<Reserva>();
        }

        private void dgvReservas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void CargarDatos()
        {
            dgvReservas.Rows.Clear();
            foreach (Reserva res in reservas)
            {
                dgvReservas.Rows.Add();
                dgvReservas.Rows[dgvReservas.Rows.Count - 1].Cells[0].Value = res.NroReserva;
                dgvReservas.Rows[dgvReservas.Rows.Count - 1].Cells[1].Value = res.Cliente.Nombre;
                dgvReservas.Rows[dgvReservas.Rows.Count - 1].Cells[2].Value = res.Propiedad.Nombre;


                if (res.Propiedad is Hotel)
                {
                    dgvReservas.Rows[dgvReservas.Rows.Count - 1].Cells[3].Value = res.Habitacion;
                }
            }
        }

        private void VerReservas_Load(object sender, EventArgs e)
        {
            eliminados = new List<long>();
            CargarDatos();
            DesactivarPermisos(Herramientas.Log.Tipo);
         

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {

        }

        private void btnExportar_Click(object sender, EventArgs e)
        {

        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            long s = Convert.ToInt64(dgvReservas.SelectedRows[0].Cells[0].Value);
            eliminados.Add(s);
            dgvReservas.Rows.RemoveAt(dgvReservas.SelectedRows[0].Index);

        }

        private void btnRecaudacion_Click(object sender, EventArgs e)
        {
            double total = 0;
            foreach (Reserva r in reservas)
            {
                total += r.CostoTotal;
            }

            MessageBox.Show(total.ToString());

        }

        private void btnExportar_Click_1(object sender, EventArgs e)
        {
           // List<string> res = new List<string>();

            //foreach (Reserva r in reservas)
           // {
            //    res.Add(r.ToString());
            //}

            string path = Application.StartupPath;
            string pathCompleto = Path.Combine(path, "Resources\\reservas.csv");
            
            FileStream fs = null;
            StreamWriter sw = null;

            try
            {
                fs = new FileStream(pathCompleto, FileMode.OpenOrCreate, FileAccess.Write);
                sw = new StreamWriter(fs);

                foreach (Reserva r in reservas)
                {
                    sw.WriteLine(r.ToString());
                   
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

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();

            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
                imprimido = true;
                imprimidos.Add(aux);
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            long s = Convert.ToInt64(dgvReservas.SelectedRows[0].Cells[0].Value);
            
            List<Reserva> auxiliar = new List<Reserva>();

            auxiliar = reservas;
            auxiliar.Sort();
            int i = auxiliar.BinarySearch(new Reserva(s));

            aux = auxiliar[i];

            Graphics g = e.Graphics;
            Image img = Image.FromFile("C:\\Users\\Aixa\\Desktop\\ROL\\Lua\\Lua1.png");
            if (aux.Propiedad.Imagenes.Count != 0)
            {
                Image prop = Image.FromFile(aux.Propiedad.Imagenes[0]);
                g.DrawImage(prop, new Point(500, 300));
            }
            g.DrawImage(img, new Point(450, 50));
            Brush brush = new SolidBrush(Color.Black);
            Font font = new Font("Arial", 12, FontStyle.Bold);
            g.DrawString("GATHOSPEDAJE", new Font("Arial", 30), brush, new Point(60, 70));
            g.DrawString("Reserva nro:", font, brush, new Point(50, 200));
            g.DrawString(aux.NroReserva.ToString(), font, brush, new Point(300, 200));
            if (aux.Original)
            {
                g.DrawString("Original", font, brush, new Point(500, 200));
            }
            else
            {
                g.DrawString("Copia", font, brush, new Point(500, 200));
            }
            g.DrawString("Nombre:", font, brush, new Point(50, 250));
            g.DrawString(aux.Cliente.Nombre, font, brush, new Point(300, 250));
            g.DrawString("Dni:", font, brush, new Point(50, 300));
            g.DrawString(aux.Cliente.Cuil.ToString(), font, brush, new Point(300, 300));
            g.DrawString("Fecha de nacimiento:", font, brush, new Point(50, 350));
            g.DrawString(aux.Cliente.FechaNacimiento.ToString("dd/mm/yy"), font, brush, new Point(300, 350));
            g.DrawString("Nro propiedad:", font, brush, new Point(50, 400));
            g.DrawString(aux.NumeroPropiedad.ToString(), font, brush, new Point(300, 400));
            g.DrawString("Habitacion nro:", font, brush, new Point(50, 450));
            g.DrawString(aux.Habitacion.ToString(), font, brush, new Point(300, 450));
            g.DrawString("Fecha de reserva:", font, brush, new Point(50, 500));
            g.DrawString(aux.FechaReserva.ToString("dd/mm/yy"), font, brush, new Point(300, 500));
            g.DrawString("Checkin:", font, brush, new Point(50, 550));
            g.DrawString(aux.CheckIn.ToString("dd/mm/yy"), font, brush, new Point(300, 550));
            g.DrawString("Checkout:", font, brush, new Point(50, 600));
            g.DrawString(aux.CheckOut.ToString("dd/mm/yy"), font, brush, new Point(300, 600));
            g.DrawString("Costo total:", font, brush, new Point(50, 650));
            g.DrawString(aux.CostoTotal.ToString(), font, brush, new Point(300, 650));
            
        }

        public void DesactivarPermisos(string tipo)
        {
            if (tipo == "0")
            {
                btnEliminar.Enabled = false;
            }
            else
            {
                btnExportar.Enabled = false;
            }
        
        }

    }
}
