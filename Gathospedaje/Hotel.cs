using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gathospedaje
{
    [Serializable]
    public class Hotel : Propiedad
    {

        List<Habitacion> habitaciones;
        int estrellas;

        public int Estrellas
        {
            get { return estrellas; }
            set { estrellas = value; }
        }

        public Hotel(string nombre, string direccion, int numero, bool cochera, bool pileta, bool wifi, bool servicioLimpieza, bool desayuno, bool mascotas, double valor, int estrellas) : base(nombre, direccion, numero, cochera, pileta, wifi, servicioLimpieza, desayuno, mascotas, valor)
        {
            this.estrellas = estrellas;
            habitaciones = new List<Habitacion>();
        }

        internal List<Habitacion> Habitaciones { get => habitaciones; set => habitaciones = value; }

        public void AgregarHabitacion(int numero, int capacidad)
        {
            habitaciones.Add(new Habitacion(numero, capacidad));
        }

        public void AgregarHabitacion(Habitacion h)
        {
            habitaciones.Add(h);
        }

        public int BuscarHabitacion(int numero)
        {
            habitaciones.Sort();
            int indice = habitaciones.BinarySearch(new Habitacion(numero, 0));
            return indice;
        }

        public bool ReservarHabitacion(int numero, List<DateTime> dias)
        {
            int indice = BuscarHabitacion(numero);


            bool plazoAceptable = true;
            foreach (DateTime dt in habitaciones[indice].CalendarioReservas)
            {
                for (int i = 0; i < dias.Count; i++)
                {
                    MessageBox.Show(dt.ToShortDateString() + " " + dias[i].ToShortDateString() + " " + plazoAceptable.ToString());
                    if (dt.ToShortDateString() == dias[i].ToShortDateString())
                    {
                        plazoAceptable = false;
                    }
                }
            }

            if (plazoAceptable)
            {
                foreach (DateTime dt in dias)
                {
                    habitaciones[indice].CalendarioReservas.Add(dt);
                }
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
