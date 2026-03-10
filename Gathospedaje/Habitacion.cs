using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gathospedaje
{
    [Serializable]
    public class Habitacion : IComparable
    {
        int numero;    
        int capacidad;
        List<DateTime> calendarioReservas; 

       public List<DateTime> CalendarioReservas
        {
            get { return calendarioReservas; }
            set { calendarioReservas = value; }
        }

        public int Numero
        {
            get { return numero; }
        }

     
        public int Capacidad
        {
            get { return capacidad; }
        }

        public Habitacion(int numero,int capacidad)
        {
            this.numero = numero;           
            this.capacidad = capacidad;
            calendarioReservas = new List<DateTime>();

        }

        public int CompareTo(object obj)
        {
            //MessageBox.Show(this.numero + " " + ((Habitacion)obj).Numero);
            return this.numero.CompareTo(((Habitacion)obj).numero);
        }

        public override string ToString()
        {
            return $"Habitación: {numero}  - Capacidad: {capacidad} personas";        
        }
       
    }
}
