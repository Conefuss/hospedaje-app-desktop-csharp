using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Gathospedaje
{
    public partial class Graficas : Form
    {
        List<Reserva> reservas;
        public Graficas(List<Reserva> reservas)
        {
            this.reservas = reservas;
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            List<Rectangle> barras = new List<Rectangle>();
            Pen pen = new Pen(Color.LightBlue, 20);
            int x = 50;
            //int y = 5;

            List<double> porcentajes = CalcularPorcentajesInquilinos();

            List<string> texto = new List<string>();
            texto.Add("2"); texto.Add("3"); texto.Add("4"); texto.Add("5"); texto.Add("6");
            int indice = 0;
            Font font = new Font("Arial", 12);
            Brush brush = Brushes.HotPink;

            Pen lapiz = new Pen(Color.Blue, 4);
            Point startPoint = new Point(55, 150);
            Point endPoint = new Point(55, 50);

            g.DrawLine(lapiz, startPoint, endPoint);

            
            g.DrawLine(lapiz, new Point(50, 148), new Point(55, 148));

            g.DrawLine(lapiz, new Point(50, 100), new Point(55, 100));

            g.DrawLine(lapiz, new Point(50, 52), new Point(55, 52));

            Point a = new Point(36, 138);
            g.DrawString("0", font, brush, a);

            Point b = new Point(27, 90);
            g.DrawString("50", font, brush, b);

            Point c = new Point(18, 40);
            g.DrawString("100", font, brush, c);

            


            foreach (int i in porcentajes)
            {

                x = x + 25;
                PointF p = new PointF(x-8, 155);
                g.DrawString(texto[indice], font, brush, p);
                indice++;

                Point comienzo = new Point(x, 150-i);
                Point final = new Point(x, 150);

                g.DrawLine(pen, comienzo, final);
                //Rectangle r = new Rectangle(x, 150-(i*35), 20, i*35);
                //g.DrawRectangle(pen, r);
            }           
        }

        private List<double> CalcularPorcentajesInquilinos()
        {
            List<double> porc = new List<double>();
            double h2 = 0;
            double h3 = 0;
            double h4 = 0;
            double h5 = 0;
            double h6 = 0;
            double total = reservas.Count;

            foreach (Reserva r in reservas)
            {
                switch (r.NumeroInquilinos)
                {
                    case 2: h2++; break;

                    case 3: h3++; break;

                    case 4: h4++; break;

                    case 5: h5++; break;

                    case 6: h6++; break;

                    default: break;
                }
            }

            if (h2 != 0)
            { porc.Add(h2/total*100); }
            else
            {
                porc.Add(0);
            }

            if (h3 != 0)
            { porc.Add(h3 / total*100); }
            else
            {
                porc.Add(0);
            }

            if (h4 != 0)
            { porc.Add(h4 / total * 100); }
            else
            {
                porc.Add(0);
            }

            if (h5 != 0)
            { porc.Add(h5 / total * 100); }
            else
            {
                porc.Add(0);
            }

            if (h6 != 0)
            { porc.Add(h6 / total * 100); }
            else
            {
                porc.Add(0);
            }

            return porc;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
           
            List<double> porc = CalcularPorcentajesTipo();
            double hotel = porc[0];
            //double casas = porc[1];
            double porcHotel = hotel * 360 / 100;
            //double porcCasas = casas * 360 / 100;            

            Graphics g = e.Graphics;
           

            Font font = new Font("Arial", 8);
            Brush pincel1 = Brushes.Blue;
            Point a = new Point(67, 170);
            g.DrawString("▇ Hoteles", font, pincel1, a);

            Brush pincel2 = Brushes.HotPink;
            Point b = new Point(67, 190);
            g.DrawString("▇ Casas", font, pincel2, b);
            g.DrawEllipse(new Pen(Color.HotPink, 45), 50, 50, 80, 80);
            g.DrawArc(new Pen(Color.Blue, 45), 50, 50, 80, 80, 0, Convert.ToInt64(porcHotel));
            
        }

        private List<double> CalcularPorcentajesTipo()
        {
            List<double> porcentajes = new List<double>();
            double casas = 0;
            double hotel = 0;

            foreach (Reserva r in reservas)
            {
                if (r.Propiedad is Hotel)
                {
                    hotel++;
                }
                else
                {
                    casas++;
                }

            }

            //MessageBox.Show(hotel.ToString());
            //MessageBox.Show(casas.ToString());

            if (hotel != 0)
            {
                porcentajes.Add(hotel / reservas.Count * 100);
                //MessageBox.Show(porcentajes[0].ToString());
            }
            else
            {
                porcentajes.Add(0);
            }

            if (casas != 0)
            {
                porcentajes.Add(casas/ reservas.Count * 100);
                //MessageBox.Show(porcentajes[1].ToString());
            }
            else
            {
                porcentajes.Add(0);
            }
            return porcentajes;
        
        }

    }
}
