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
    public partial class ClienteForm : Form
    {
        Cliente nuevoCliente;
        string nombre;
        long cuil;
        DateTime nacimiento;

        public Cliente NuevoCliente
        {
            get { return nuevoCliente; }
        }
        public ClienteForm()
        {
            InitializeComponent();
        }

        private void tbNombre_TextChanged(object sender, EventArgs e)
        {
            nombre = tbNombre.Text;
        }

        private void tbCuil_TextChanged(object sender, EventArgs e)
        {
            cuil = Convert.ToInt64(tbCuil.Text);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            nacimiento = dtpNacimiento.Value;
            nuevoCliente = new Cliente(nombre, cuil, nacimiento);
        }
    }
}
