using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gathospedaje
{
    [Serializable]
    public class Cliente:IComparable
    {
        string nombre;
        long cuil;
        DateTime fechaNacimiento;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public long Cuil
        {
            get { return cuil; }
            set { cuil = value; }
        }

        public DateTime FechaNacimiento { get => fechaNacimiento; set => fechaNacimiento = value; }

        public Cliente(long cuil)
        {
           
            this.cuil = cuil;

        }

            public Cliente(string nombre, long cuil, DateTime f)
        { 
            this.nombre = nombre;
            this.cuil = cuil;
            this.fechaNacimiento = f;
            //string c = cuil.ToString();

            /*if (c.Length == 11)
            {
                this.cuil = cuil;
            }
            else
            {
                throw new CuilInvalidoException();
            }*/
        }

        public int CompareTo(object obj)
        {
            return this.cuil.CompareTo(((Cliente)obj).cuil);
        }

        override public string ToString()
        { 
        return nombre+";"+cuil+";"+fechaNacimiento.ToString();
        }

    }
}
