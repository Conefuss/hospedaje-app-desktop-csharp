using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gathospedaje
{
    [Serializable]
    public class Propiedad : IComparable
    {
  
        protected string nombre;
        protected string direccion;
        protected double valor;
        protected int numero;

        protected bool cochera;
        protected bool pileta;
        protected bool wifi;
        protected bool servicioLimpieza;
        protected bool desayuno;
        protected bool mascotas;
        private List<string> imagenes = new List<string>();

        public Propiedad(int numero)
        {
            this.numero = numero;
            imagenes = new List<string>();
        }

        public Propiedad(string nombre, string direccion, int numero, bool cochera, bool pileta, bool wifi, bool servicioLimpieza, bool desayuno, bool mascotas, double valor)
        {

            this.nombre = nombre;
            this.direccion = direccion;
            this.numero = numero;
            this.cochera = cochera;
            this.pileta = pileta;
            this.wifi = wifi;
            this.servicioLimpieza = servicioLimpieza;
            this.desayuno = desayuno;
            this.mascotas = mascotas;
            this.valor = valor;
            imagenes = new List<string>();
   
        }       

        public List<string> Imagenes
        {
            get { return imagenes; }
            set { imagenes = value; }
        }

        public void AgregarImagen(string img)
        {
            if (imagenes.Count < 3)
            {
                imagenes.Add(img);
            }
            else
            {
                throw new LimiteAlcanzadoException("Limite de imagenes alcanzado");
            }            
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Direccion
        {
            get { return direccion; }
            set { direccion = value; }
        }

        public int Numero
        {
            get { return numero; }
            set { numero = value; }
        }

        public double Valor
        {
            get { return valor; }
            set { valor = value; }
        }

        public bool Cochera
        {
            get { return cochera; }
            set { cochera = value; }
        }

        public bool Pileta
        {
            get { return pileta; }
            set { pileta = value; }
        }

        public bool Wifi
        {
            get { return wifi; }
            set { wifi = value; }

        }

        public bool ServicioLimpieza
        {
            get { return servicioLimpieza; }
            set { servicioLimpieza = value; }
        }

        public bool Desayuno
        {
            get { return desayuno; }
            set { desayuno = value; }
        }

        public bool Mascotas
        {
            get { return mascotas; }
            set { mascotas = value; }
        }
        
        public int CompareTo(object obj)
        {
            return this.numero.CompareTo(((Propiedad)obj).numero);
        }



    }
}
