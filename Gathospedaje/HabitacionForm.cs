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
    public partial class HabitacionForm : Form
    {
        int num;
        int capacidad;

        public int Num { get => num; set => num = value; }
        public int Capacidad { get => capacidad; set => capacidad = value; }

        public HabitacionForm()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
             
        }

        private void tbNumero_TextChanged(object sender, EventArgs e)
        {
             num = Convert.ToInt32(tbNumero.Text);
        }

        private void tbCapacidad_TextChanged(object sender, EventArgs e)
        {
            capacidad = Convert.ToInt32(tbCapacidad.Text);

        }
    }
}
