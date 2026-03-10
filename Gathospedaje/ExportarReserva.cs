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
    public partial class ExportarReserva : Form
    {
        long nroReserva;

        public long NroReserva
        {
            get { return nroReserva; }
        }
        public ExportarReserva()
        {
            InitializeComponent();
        }

        private void tbNroReserva_TextChanged(object sender, EventArgs e)
        {
            nroReserva = Convert.ToInt64(tbNroReserva.Text);
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {

        }
    }
}
