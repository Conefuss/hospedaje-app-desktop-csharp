using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gathospedaje
{
    public partial class Login : Form
    {
        string usuario;
        string pass;
        bool flag;

        public string Usuario { get => usuario; set => usuario = value; }
        public string Pass { get => pass; set => pass = value; }
        public bool Flag { get => flag; set => flag = value; }

        public Login()
        {
            InitializeComponent();
        }

        private void tbUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {
            flag = true;
            string path = "Cuentas";
            string pathBin = Path.Combine(path, Application.StartupPath);
            //string pathAux = "C:\\Users\\Aixa\\Desktop\\Cuentas";
            
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            usuario = tbUsuario.Text;
            pass = tbPass.Text;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Application.Exit();
            //flag = false;
            this.Close();
        }
    }
}

