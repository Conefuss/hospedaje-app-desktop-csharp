using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gathospedaje
{
    [Serializable]
    public class Casa : Propiedad
    {
        protected int plazoMinimo;
        protected int capacidad;
        protected List<DateTime> calendarioReservas;

        public int Capacidad
        {
            get { return capacidad; }
            set
            {
                capacidad = value;
            }
        }

        public int PlazoMinimo
        {
            get { return plazoMinimo; }
            set { plazoMinimo = value; }
        }
        public List<DateTime> CalendarioReservas
        {
            get { return calendarioReservas; }
            set { calendarioReservas = value; }
        }
        public Casa(string nombre, string direccion, int numero, bool cochera, bool pileta, bool wifi, bool servicioLimpieza, bool desayuno, bool mascotas, double valor, int capacidad, int plazoMinimo = 3) : base(nombre, direccion, numero, cochera, pileta, wifi, servicioLimpieza, desayuno, mascotas, valor)
        {
            this.capacidad = capacidad;
            this.plazoMinimo = plazoMinimo;
            calendarioReservas = new List<DateTime>();
        }



    }
}
