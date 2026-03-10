using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gathospedaje
{
    [Serializable]
    public class SistemaGathospedaje
    {
        List<Propiedad> propiedades = new List<Propiedad>();
        List<Cliente> clientes = new List<Cliente>();
        List<Reserva> reservas = new List<Reserva>();


        public List<Propiedad> Propiedades
        {
            get { return propiedades; }
        }

        public List<Cliente> Clientes
        {
            get { return clientes; }

        }

        public List<Reserva> Reservas
        {
            get { return reservas; }
        }

        public void AgregarPropiedad(Propiedad p)
        {
            propiedades.Add(p);
        }

        /*public void AgregarHotel(string nombre, string direccion, int numero, bool cochera, bool pileta, bool wifi, bool servicioLimpieza, bool desayuno, bool mascotas, double valor, int estrellas)
        {
            propiedades.Add(new Hotel(nombre, direccion, numero, cochera, pileta, wifi, servicioLimpieza, desayuno, mascotas, valor, estrellas));
        }


        public void AgregarCasa(string nombre, string direccion, int numero, bool cochera, bool pileta, bool wifi, bool servicioLimpieza, bool desayuno, bool mascotas, double valor, int capacidad, int plazoMinimo)
        {
            propiedades.Add(new Casa(nombre, direccion, numero, cochera, pileta, wifi, servicioLimpieza, desayuno, mascotas, valor, capacidad, plazoMinimo));
        }

        public void AgregarCasaFinDeSemana(string nombre, string direccion, int numero, bool cochera, bool pileta, bool wifi, bool servicioLimpieza, bool desayuno, bool mascotas, double valor, int capacidad, int plazoMinimo = 3)
        {
            propiedades.Add(new Casa(nombre, direccion, numero, cochera, pileta, wifi, servicioLimpieza, desayuno, mascotas, valor, capacidad, plazoMinimo));
        }*/

        //public void AgregarCliente(string nombre, long cuil, DateTime nacimiento)
        //{
        //    clientes.Add(new Cliente(nombre, cuil, nacimiento));
        //}

        public void AgregarCliente(Cliente cliente)
        {
            clientes.Add(cliente);
        }

        public void AgregarReserva(Reserva r)
        {


            List<DateTime> diasReservados = new List<DateTime>();
            bool plazoAceptable = true;
            DateTime ci = r.CheckIn;
            DateTime aux = ci;


            while (aux.ToShortDateString() != r.CheckOut.ToShortDateString())
            {
                diasReservados.Add(aux);
                aux = aux.AddDays(1);
            }
            diasReservados.Add(aux);
            int indice = BuscarPropiedad(r.NumeroPropiedad);

            if (r.Propiedad is Casa)
            {
                /*foreach (DateTime dt in ((Casa)propiedades[indice]).CalendarioReservas)
                {
                    for (int i = 0; i < diasReservados.Count; i++)
                    {
                        if (dt.ToShortDateString() == diasReservados[i].ToShortDateString())
                        {
                            plazoAceptable = false;
                        }
                    }
                }*/


                //if (plazoAceptable)
                //{
                    foreach(DateTime dt in diasReservados)
                    {
                        ((Casa)propiedades[indice]).CalendarioReservas.Add(dt);
                    }
                    reservas.Add(r);
                    //return true;
                //}
                //else
                //{
                  //  return false;
                //}
            }
            else
            {
                // if (Propiedades[indice] is Hotel)
                //{
                ((Hotel)propiedades[indice]).ReservarHabitacion(r.Habitacion, diasReservados);
                    reservas.Add(r);
                   
                //}
                //else
                //{
                 //   return false;
                //}

            }


        }
        public bool AgregarReserva(long nro, string direccion, int nroP, int nroI, string datosI, DateTime cI, DateTime cO, double costoD, double costoT)
        {
            List<DateTime> diasReservados = new List<DateTime>();
            bool plazoAceptable = true;
            while (cI.CompareTo(cO) != 0)
            {
                diasReservados.Add(cI);
                cO.AddDays(1);
            }

            int indice = BuscarPropiedad(nroP);

            foreach (DateTime dt in ((Casa)propiedades[indice]).CalendarioReservas)
            {
                for (int i = 0; i < diasReservados.Count; i++)
                {
                    if (dt == diasReservados[i])
                    {
                        plazoAceptable = false;
                    }
                }
            }

            if (plazoAceptable)
            {
                for (int i = 0; i < diasReservados.Count; i++)
                {
                    ((Casa)propiedades[indice]).CalendarioReservas.Add(diasReservados[i]);
                }
                reservas.Add(new Reserva(nro, direccion, nroP, nroI, datosI, cI, cO, costoD, costoT));
                return true;
            }
            else
            {
                return false;
            }
        }

       /* public bool AgregarReserva(long nro, string direccion, int nroP, int nroI, string datosI, DateTime cI, DateTime cO, double costoD, double costoT, int habitacion)
        {
            List<DateTime> diasReservados = new List<DateTime>();
            bool plazoAceptable = true;
            DateTime aux = cI;
            while (aux.ToShortDateString() != cO.ToShortDateString())
            {
                diasReservados.Add(aux);
                aux.AddDays(1);
            }
            diasReservados.Add(aux);
            int indice = BuscarPropiedad(nroP);

            foreach (DateTime dt in ((Casa)propiedades[indice]).CalendarioReservas)
            {
                for (int i = 0; i < diasReservados.Count; i++)
                {
                    if (dt.ToShortDateString() == diasReservados[i].ToShortDateString())
                    {
                        plazoAceptable = false;
                    }
                }
            }

            if (plazoAceptable)
            {
                for (int i = 0; i < diasReservados.Count; i++)
                {
                    ((Hotel)propiedades[indice]).ReservarHabitacion(habitacion, diasReservados);
                }
                reservas.Add(new Reserva(nro, direccion, nroP, nroI, datosI, cI, cO, costoD, costoT, habitacion));
                return true;
            }
            else
            {
                return false;
            }
        }*/

        public int BuscarPropiedad(int numero)
        {
            propiedades.Sort();
            int indice = propiedades.BinarySearch(new Propiedad(numero));
            return indice;
        }

        public int BuscarCliente(long cuil)
        {
            clientes.Sort();
            int indice = clientes.BinarySearch(new Cliente(cuil));
            return indice;
        }

        public int BuscarReserva(long nro)
        {
            reservas.Sort();
            int indice = reservas.BinarySearch(new Reserva(nro));
            return indice;
        }

        public void EliminarPropiedad(int nro)
        {
            int indice = BuscarPropiedad(nro);
            propiedades.Remove(propiedades[indice]);
        }

        public void EliminarReserva(long nro)
        {
            int indice = BuscarReserva(nro);
            propiedades.Sort();
            int prop = propiedades.BinarySearch(new Propiedad(reservas[indice].Propiedad.Numero));
            DateTime ci = reservas[indice].CheckIn;
            DateTime co = reservas[indice].CheckOut;
            DateTime aux = ci;
            if (reservas[indice].Propiedad is Hotel)
            {
                
                int hab = ((Hotel)propiedades[prop]).BuscarHabitacion(reservas[indice].Habitacion);
                while (aux.ToShortDateString() != co.ToShortDateString())
                {

                    ((Hotel)propiedades[prop]).Habitaciones[hab].CalendarioReservas.Remove(aux);
                    aux = aux.AddDays(1);
                }
                ((Hotel)propiedades[prop]).Habitaciones[hab].CalendarioReservas.Remove(aux);
            }
            else if (reservas[indice].Propiedad is Casa)
            {
                while (aux.ToShortDateString() != co.ToShortDateString())
                {

                    ((Casa)propiedades[prop]).CalendarioReservas.Remove(aux);
                    aux = aux.AddDays(1);
                }
                ((Casa)propiedades[prop]).CalendarioReservas.Remove(aux);
            }

            reservas.Remove(reservas[indice]);
        }

        /* public void EditarReserva(long nro, string direccion, int nroP, int nroI, string datosI, DateTime cI, DateTime cO, double costoD, double costoT)
         {
             EliminarReserva(nro);
             AgregarReserva(nro, direccion, nroP, nroI, datosI, cI, cO, costoD, costoT);

         }

         public void EditarReserva(long nro, string direccion, int nroP, int nroI, string datosI, DateTime cI, DateTime cO, double costoD, double costoT, int habitacion)
         {
             EliminarReserva(nro);
             AgregarReserva(nro, direccion, nroP, nroI, datosI, cI, cO, costoD, costoT, habitacion);

         }

         public void EditarReserva(Reserva reserva)
         {
             int indice = BuscarReserva(reserva.NroReserva);
             reservas[indice] = reserva;
         }
        */
        public void EditarPropiedad(Propiedad prop)
        {
            int indice = BuscarPropiedad(prop.Numero);

            MessageBox.Show(indice.ToString());

            propiedades[indice].Nombre = prop.Nombre;
            propiedades[indice].Direccion = prop.Direccion;
            propiedades[indice].Numero = prop.Numero;
            propiedades[indice].Cochera = prop.Cochera;
            propiedades[indice].Pileta = prop.Pileta;
            propiedades[indice].Wifi = prop.Wifi;
            propiedades[indice].ServicioLimpieza = prop.ServicioLimpieza;
            propiedades[indice].Desayuno = prop.Desayuno;
            propiedades[indice].Mascotas = prop.Mascotas;
            propiedades[indice].Valor = prop.Valor;

            if (prop is Hotel)
            {
                ((Hotel)propiedades[indice]).Estrellas = ((Hotel)prop).Estrellas;
            }
            else if (prop is CasaFinDeSemana)
            {
                ((CasaFinDeSemana)propiedades[indice]).PlazoMinimo = 3;
                ((CasaFinDeSemana)propiedades[indice]).Capacidad = ((Casa)prop).Capacidad;
            }
            else
            {
                ((Casa)propiedades[indice]).PlazoMinimo = ((Casa)prop).PlazoMinimo;
                ((Casa)propiedades[indice]).Capacidad = ((Casa)prop).Capacidad;

            }

        }
        
        public void ImportarReserva(FileStream fs)
        {
            StreamReader archivo = new StreamReader(fs);
            try
            {             

                Reserva reservaAux;
                

                while (!archivo.EndOfStream)
                {
                    string informacion = archivo.ReadLine();
                    string[] datos = informacion.Split(';');

                    int iP = BuscarPropiedad(Convert.ToInt32(datos[0]));
                    int iC = BuscarCliente(Convert.ToInt64(datos[1]));
                    int cantP = Convert.ToInt32(datos[2]);
                    DateTime dt = Convert.ToDateTime(datos[3]);
                    DateTime ci = Convert.ToDateTime(datos[4]);
                    DateTime co = Convert.ToDateTime(datos[5]);


                    if (propiedades[iP] is Hotel)
                    {
                        int hab = Convert.ToInt32(datos[6]);
                        reservaAux = new Reserva(propiedades[iP], clientes[iC], cantP, dt, ci, co, hab);
                    }
                    else
                    {
                        reservaAux = new Reserva(propiedades[iP], clientes[iC], cantP, dt, ci, co);
                    }

                    reservas.Add(reservaAux);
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
        /* Reserva reservaImportada;
         StreamReader archivo = new StreamReader(fs);
         string informacion = archivo.ReadLine();
         string[] datos = informacion.Split(';');

         int indiceP = BuscarPropiedad(Convert.ToInt32(datos[0]));
         int indiceC = BuscarCliente(Convert.ToInt64(datos[1]));
         int cantP = Convert.ToInt32(datos[2]);
         DateTime fechaReserva = Convert.ToDateTime(datos[3]);
         DateTime checkIn = Convert.ToDateTime(datos[4]);
         DateTime checkOut = Convert.ToDateTime(datos[5]);

         if (datos.Length > 6)
         {
             int habitacion = Convert.ToInt32(datos[5]);
             reservaImportada = new Reserva(propiedades[indiceP], clientes[indiceC], cantP, fechaReserva, checkIn, checkOut, habitacion);

         }
         else
         {
             reservaImportada = new Reserva(propiedades[indiceP], clientes[indiceC], cantP, fechaReserva, checkIn, checkOut);
         }*/


        /*string[] datos = informacion.Split(';');
        long nroReserva = Convert.ToInt64(datos[0]);
        string direccion = datos[1];
        int numeroPropiedad = Convert.ToInt32(datos[2]);
        int numeroInquilinos = Convert.ToInt32(datos[3]);
        string datosInquilino = datos[4];
        DateTime fechaReserva = DateTime.Now;
        DateTime checkIn = Convert.ToDateTime(datos[5]);
        DateTime checkOut = Convert.ToDateTime(datos[6]);
        double costoPorDia = Convert.ToDouble(datos[7]);
        double costoTotal = Convert.ToDouble(datos[8]);
        int habitacion = -1;*/

        /*if (propiedades[indice] is Hotel)
       {
           AgregarReserva(nroReserva, direccion, numeroPropiedad, numeroInquilinos, datosInquilino, checkIn, checkOut, costoPorDia, costoTotal, habitacion);
       }
       if (propiedades[indice] is Casa)
       {
           AgregarReserva(nroReserva, direccion, numeroPropiedad, numeroInquilinos, datosInquilino, checkIn, checkOut, costoPorDia, costoTotal);
       }*/


        public void ExportarReserva()
        {
            FileStream fs = null;
            StreamWriter archivo = null;

            try
            {
                string path = "Reservas.csv";
                string pathAux = $"C:\\Users\\Aixa\\Desktop\\{path}";
                //string pathBin = Path.Combine(path, Application.StartupPath);

                fs = new FileStream(pathAux, FileMode.Create, FileAccess.Write);
                archivo = new StreamWriter(fs);
                foreach (Reserva r in reservas)
                {
                    archivo.WriteLine(r.ToString());
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }

            finally
            {
                archivo.Close();
                fs.Close();
            }
        }
    }
}
