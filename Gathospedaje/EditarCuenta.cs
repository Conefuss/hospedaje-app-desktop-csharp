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
    public partial class EditarCuenta : Form
    {
        string pass;
        public EditarCuenta()
        {
            InitializeComponent();
        }

        public string Pass { get => pass; set => pass = value; }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            pass = tbPass.Text;
        }

        private void EditarCuenta_Load(object sender, EventArgs e)
        {
            string usuario = Herramientas.Log.Usuario;
            int indice = usuario.Count() - 3;
            string nueva = "";


            for (int i = 0; i < indice; i++)
            {
                nueva = nueva + "*";
            }
            lbUsuario.Text = nueva + usuario.Substring(indice);
        }
    }
}
