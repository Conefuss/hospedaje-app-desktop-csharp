using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security;
using System.Threading;

namespace Gathospedaje
{
    public partial class Form1 : Form
    {
        SistemaGathospedaje Gathospedaje;
        List<Cuenta> listaAuxiliar;


        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listaAuxiliar = new List<Cuenta>();




            bool verificado = false;
            //string path = "Sistema";
            //string pathBin = Path.Combine(path, Application.StartupPath);
            string pathAux = "C:\\Users\\Aixa\\Desktop\\Sistema";
            FileStream fs1 = null;
            
            try
            {
                if (File.Exists(pathAux))
                {
                    fs1 = new FileStream(pathAux, FileMode.OpenOrCreate, FileAccess.Read);
                    BinaryFormatter bf = new BinaryFormatter();
                    Gathospedaje = bf.Deserialize(fs1) as SistemaGathospedaje;
                }
                else
                {
                    Gathospedaje = new SistemaGathospedaje();
                }
                CargarDatos(Gathospedaje.Propiedades);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
            finally
            {
                fs1.Dispose();
                
            }

            // string ruta = "Cuentas";
            //string rutaCompleta = Path.Combine(ruta, Application.StartupPath);
            string rutaAux = "C:\\Users\\Aixa\\Desktop\\Cuentas";

            FileStream fs = null;

            try
            {
                if (File.Exists(rutaAux))
                {

                    fs = new FileStream(rutaAux, FileMode.OpenOrCreate, FileAccess.Read);
                    BinaryFormatter bf = new BinaryFormatter();
                    listaAuxiliar = bf.Deserialize(fs) as List<Cuenta>;
                }
                else
                {
                    listaAuxiliar.Add(new Cuenta("admin", "admin", "1"));
                    listaAuxiliar.Add(new Cuenta("aixa", "aixa", "0"));
                }
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
            finally
            {
                fs.Dispose();
            }
            

            Herramientas.Lista = listaAuxiliar;
            Login log = new Login();
            Herramientas.Lista.Sort();
            bool bandera = true;
            while (!verificado && bandera)
            {
                if (log.ShowDialog() == DialogResult.OK)
                {
                    int indice = Herramientas.Lista.BinarySearch(new Cuenta(log.Usuario));
                    if (indice >= 0)
                    {

                        if (Herramientas.Lista[indice].Pass == log.Pass)
                        {

                            Herramientas.setLogeado(new Cuenta(log.Usuario, log.Pass, Herramientas.Lista[indice].Tipo));
                            verificado = true;
                        }
                        else
                        {
                            MessageBox.Show("Contrasena incorrecta");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Usuario no encontrado");
                    }
                }
                else
                {
                    bandera = false;                    
                }
            }

            if (bandera == false)
            {
                Application.Exit();
            }
            else
            {
                desactivarPermisos(Herramientas.Log.Tipo);
                long mayor = 0;
                foreach (Reserva r in Gathospedaje.Reservas)
                {
                    if (r.NroReserva > mayor)
                    {
                        mayor = r.NroReserva;
                    }
                }
                IDReserva.SetID(mayor);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int numero = Convert.ToInt32(dgvPropiedades.SelectedRows[0].Cells[0].Value);

            int indice = Gathospedaje.BuscarPropiedad(numero);
            //Propiedad prop = Gathospedaje.Propiedades[indice];
            if (e.ColumnIndex == 5 && Herramientas.Log.Tipo == "0")
            {


                ReservaForm reserva = new ReservaForm(Gathospedaje.Propiedades[indice], Gathospedaje.Clientes);

                if (reserva.ShowDialog() == DialogResult.OK)
                {

                    Gathospedaje.AgregarReserva(reserva.NuevaReserva);

                    //  Gathospedaje.Propiedades[indice] = reserva.NuevaReserva.Propiedad;
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            //string path = "Sistema";
            //string pathBin = Path.Combine(path, Application.StartupPath);
            string pathAux = "C:\\Users\\Aixa\\Desktop\\Sistema";
            FileIOPermission permisos = new FileIOPermission(FileIOPermissionAccess.AllAccess, Application.StartupPath);
            permisos.Demand();
            FileStream fs = null;
            try
            {
                fs = new FileStream(pathAux, FileMode.Create, FileAccess.Write);

                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fs, Gathospedaje);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
            finally
            {
                fs.Dispose();
            }

            listaAuxiliar = Herramientas.Lista;


            //string ruta = "Cuentas";
            //string rutaCompleta = Path.Combine(ruta, Application.StartupPath);
            string rutaAux = "C:\\Users\\Aixa\\Desktop\\Cuentas";
            
            try
            {
                fs = new FileStream(rutaAux, FileMode.Create, FileAccess.Write);

                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fs, listaAuxiliar);
            }
            catch (Exception ee)
            {
                MessageBox.Show(ee.Message);
            }
            finally
            {
                fs.Dispose();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dgvPropiedades.SelectedRows.Count > 0)
            {
                int numero = Convert.ToInt32(dgvPropiedades.SelectedRows[0].Cells[0].Value);
                int indice = dgvPropiedades.SelectedRows[0].Index;
                Gathospedaje.EliminarPropiedad(numero);
                dgvPropiedades.Rows.RemoveAt(indice);
            }
            CargarDatos(Gathospedaje.Propiedades);
        }

        private void CargarDatos(List<Propiedad> propiedades)
        {
            dgvPropiedades.Rows.Clear();
            foreach (Propiedad prop in propiedades)
            {
                dgvPropiedades.Rows.Add();
                dgvPropiedades.Rows[dgvPropiedades.Rows.Count - 1].Cells[0].Value = prop.Numero;
                dgvPropiedades.Rows[dgvPropiedades.Rows.Count - 1].Cells[2].Value = prop.Nombre;
                dgvPropiedades.Rows[dgvPropiedades.Rows.Count - 1].Cells[3].Value = prop.Direccion;

                if (prop is Hotel)
                {

                    dgvPropiedades.Rows[dgvPropiedades.Rows.Count - 1].Cells[1].Value = "Hotel";
                    dgvPropiedades.Rows[dgvPropiedades.Rows.Count - 1].Cells[4].Value = "-";
                }
                else if (prop is Casa)
                {

                    if (prop is CasaFinDeSemana)
                    {
                        dgvPropiedades.Rows[dgvPropiedades.Rows.Count - 1].Cells[1].Value = "Casa Fin de Semana";
                    }
                    else
                    {
                        dgvPropiedades.Rows[dgvPropiedades.Rows.Count - 1].Cells[1].Value = "Casa Temporal";
                    }

                    dgvPropiedades.Rows[dgvPropiedades.Rows.Count - 1].Cells[4].Value = ((Casa)prop).Capacidad;
                }
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            NuevoAlojamientoForm nuevaPropiedad = new NuevoAlojamientoForm();
            if (nuevaPropiedad.ShowDialog() == DialogResult.OK)
            {
                Propiedad propiedad = nuevaPropiedad.PropiedadAux;


                Gathospedaje.AgregarPropiedad(propiedad);


            }
            CargarDatos(Gathospedaje.Propiedades);

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {


            if (dgvPropiedades.SelectedRows.Count > 0)
            {

                int indice = Gathospedaje.BuscarPropiedad(Convert.ToInt32(dgvPropiedades.SelectedRows[0].Cells[0].Value));

                NuevoAlojamientoForm nuevaPropiedad = new NuevoAlojamientoForm(Gathospedaje.Propiedades[indice]);



                if (nuevaPropiedad.ShowDialog() == DialogResult.OK)
                {

                    Gathospedaje.EditarPropiedad(nuevaPropiedad.PropiedadAux);

                }
                CargarDatos(Gathospedaje.Propiedades);
            }
        }

        private void dgvPropiedades_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnVer_Click(object sender, EventArgs e)
        {
            int indice = Gathospedaje.BuscarPropiedad(Convert.ToInt32(dgvPropiedades.SelectedRows[0].Cells[0].Value));

            Propiedad prop = Gathospedaje.Propiedades[indice];
            VerPropiedadForm verProp = new VerPropiedadForm(prop, Gathospedaje.Reservas);
            verProp.Show();
        }

        private void propiedadesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void clientesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ClienteForm nuevoCliente = new ClienteForm();

            if (nuevoCliente.ShowDialog() == DialogResult.OK)
            {
                Gathospedaje.AgregarCliente(nuevoCliente.NuevoCliente);
            }
        }

        private void reservasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VerReservas reservas = new VerReservas(Gathospedaje.Reservas);

            if (reservas.ShowDialog() == DialogResult.OK)
            {
                foreach (long l in reservas.Eliminados)
                {
                    Gathospedaje.EliminarReserva(l);
                }

                if (reservas.Imprimido)
                {
                    int indice;
                    Gathospedaje.Reservas.Sort();
                    foreach (Reserva r in reservas.Imprimidos)
                    {
                        indice = Gathospedaje.Reservas.BinarySearch(new Reserva(r.NroReserva));
                        Gathospedaje.Reservas[indice].Original = false;
                    }
                }
            }
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1 = new OpenFileDialog();
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string archivo = openFileDialog1.FileName;
                FileStream fs = new FileStream(archivo, FileMode.Open, FileAccess.Read);
                foreach (Propiedad p in Gathospedaje.Propiedades)
                {

                    if (p is Hotel)
                    {

                        foreach (Habitacion h in ((Hotel)p).Habitaciones)
                        {
                            h.CalendarioReservas.Clear();
                        }


                    }
                    else
                    {
                        ((Casa)p).CalendarioReservas.Clear();
                    }
                }

                Gathospedaje.Reservas.Clear();
                Gathospedaje.ImportarReserva(fs);
            }
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void exportarToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Gathospedaje.ExportarReserva();

        }

        private void btnGraficas_Click(object sender, EventArgs e)
        {
            Graficas graficas = new Graficas(Gathospedaje.Reservas);
            graficas.Show();
        }

        private void exportarReservasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string path = Application.StartupPath;
            string pathCompleto = Path.Combine(path, "reservas.csv");

            FileStream fs = null;
            StreamWriter sw = null;

            try
            {
                fs = new FileStream(pathCompleto, FileMode.Create, FileAccess.Write);
                sw = new StreamWriter(fs);

                foreach (Reserva r in Gathospedaje.Reservas)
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

        private void exportarUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string path = Application.StartupPath;
            string pathCompleto = Path.Combine(path, "usuarios.csv");

            FileStream fs = null;
            StreamWriter sw = null;

            try
            {
                fs = new FileStream(pathCompleto, FileMode.OpenOrCreate, FileAccess.Write);
                sw = new StreamWriter(fs);

                foreach (Cliente r in Gathospedaje.Clientes)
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

        private void agregarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void desactivarPermisos(String tipo)
        {
            if (tipo == "0")
            {
                editarToolStripMenuItem.Enabled = false;
                agregarToolStripMenuItem.Enabled = false;
                btnEditar.Enabled = false;
                btnNuevo.Enabled = false;
                btnEliminar.Enabled = false;
            }
            else
            {
                //desactivar ultima columna
                archivoToolStripMenuItem.Enabled = false;
                modificarMiContrasenaToolStripMenuItem.Enabled = false;
            }
        }

        private void agregarToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            AgregarCuenta nueva = new AgregarCuenta();
            if (nueva.ShowDialog() == DialogResult.OK)
            {
                Herramientas.Lista.Add(nueva.Nueva);
            }
        }

        private void modificarMiContrasenaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Herramientas.Lista.Sort();
            int indice = Herramientas.Lista.BinarySearch(new Cuenta(Herramientas.Log.Usuario));

            EditarCuenta editar = new EditarCuenta();
            if (editar.ShowDialog() == DialogResult.OK)
            {

                Herramientas.Lista[indice].Pass = editar.Pass;
            }
        }

        private void pbBuscar_MouseEnter(object sender, EventArgs e)
        {
            pbBuscar.BackColor = Color.LightPink;
        }

        private void pbBuscar_MouseLeave(object sender, EventArgs e)
        {
            pbBuscar.BackColor = Color.White;
        }

        private void pbBuscar_Click(object sender, EventArgs e)
        {
            List<Propiedad> lista = new List<Propiedad>();
            string texto = tbBusqueda.Text.ToLower();
            switch (cbFiltrar.SelectedIndex)
            {
                case 0:
                    {
                        foreach (Propiedad p in Gathospedaje.Propiedades)
                        {

                            if (p.Direccion.ToLower().Contains(texto))
                            {
                                lista.Add(p);
                            }
                        }
                    }
                    break;

                case 1:
                    {
                        bool existe;
                        bool encontrado = false;
                        List<Propiedad> listaAuxiliar = new List<Propiedad>();
                        int cantidad = Convert.ToInt32(texto);
                        foreach (Propiedad p in Gathospedaje.Propiedades)
                        {

                            if (p is Hotel)
                            {
                                if (((Hotel)p).Habitaciones.Count != 0)
                                {
                                    existe = false;

                                    int i = 0;

                                    while (!existe && i < ((Hotel)p).Habitaciones.Count)
                                    {


                                        if (((Hotel)p).Habitaciones[i].Capacidad == cantidad)
                                        {
                                            lista.Add(p);
                                            existe = true;
                                            encontrado = true;

                                        }
                                        i++;
                                    }

                                }
                            }
                            if (p is Casa)
                            {
                                if (((Casa)p).Capacidad == cantidad)
                                {
                                    lista.Add(p);
                                    encontrado = true;
                                }
                            }
                        }


                        if (!encontrado)
                        {
                            foreach (Propiedad p in Gathospedaje.Propiedades)
                            {


                                if (p is Hotel)
                                {
                                    if (((Hotel)p).Habitaciones.Count != 0)
                                    {
                                        existe = false;

                                        int i = 0;

                                        while (!existe && i < ((Hotel)p).Habitaciones.Count)
                                        {


                                            if (((Hotel)p).Habitaciones[i].Capacidad > cantidad)
                                            {
                                                if (!lista.Contains(p))
                                                {
                                                    lista.Add(p);
                                                }

                                            }
                                            i++;
                                        }

                                    }
                                }
                                if (p is Casa)
                                {
                                    if (((Casa)p).Capacidad > cantidad)
                                    {
                                        lista.Add(p);
                                    }
                                }
                            }
                        }
                    }
                    break;

                case 2:
                    {

                        foreach (Propiedad p in Gathospedaje.Propiedades)
                        {
                            bool aux = false;

                            if (p is Hotel)
                            {
                                bool existe = false;
                                if (((Hotel)p).Habitaciones.Count != 0)
                                {
                                    int i = 0;

                                    while (!existe && i < ((Hotel)p).Habitaciones.Count)
                                    {
                                        foreach (DateTime d in ((Hotel)p).Habitaciones[i].CalendarioReservas)
                                        {

                                            if (d.ToShortDateString() == DateTime.Today.ToShortDateString())
                                            {
                                                aux = true;
                                                existe = true;
                                            }
                                        }
                                        i++;
                                    }
                                }
                            }
                            else if (p is Casa)
                            {

                                foreach (DateTime d in ((Casa)p).CalendarioReservas)
                                {
                                    if (d.ToShortDateString() == DateTime.Today.ToShortDateString())
                                    {

                                        aux = true;
                                    }
                                }
                            }

                            if (!aux)
                            {
                                lista.Add(p);
                            }

                        }
                    }
                    break;

                case 3:
                    {
                        foreach (Propiedad p in Gathospedaje.Propiedades)
                        {
                            bool aux = false;

                            if (p is Hotel)
                            {
                                bool existe = false;
                                if (((Hotel)p).Habitaciones.Count != 0)
                                {
                                    int i = 0;

                                    while (!existe && i < ((Hotel)p).Habitaciones.Count)
                                    {
                                        foreach (DateTime d in ((Hotel)p).Habitaciones[i].CalendarioReservas)
                                        {

                                            if (d.ToShortDateString() == DateTime.Today.ToShortDateString())
                                            {
                                                aux = true;
                                                existe = true;
                                            }
                                        }

                                        i++;

                                    }
                                }
                            }
                            else if (p is Casa)
                            {

                                foreach (DateTime d in ((Casa)p).CalendarioReservas)
                                {
                                    if (d.ToShortDateString() == DateTime.Today.ToShortDateString())
                                    {

                                        aux = true;
                                    }
                                }
                            }

                            if (aux)
                            {
                                lista.Add(p);
                            }
                        }
                    }
                    break;

                default:
                    { }
                    break;
            }
            CargarDatos(lista);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            CargarDatos(Gathospedaje.Propiedades);
            tbBusqueda.Text = "";
            cbFiltrar.Text = "Filtrar";
        }

        private void ayudaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("opera.exe", "http://127.0.0.1:5500/gathospedaje.html");
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("opera.exe", "http://127.0.0.1:5500/index.html");
        }
    }
}
