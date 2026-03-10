using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gathospedaje
{
    [Serializable]
    public class Cuenta:IComparable
    {
        string usuario;
        string pass;
        string tipo;

        public Cuenta(string usuario, string pass, string tipo)
        { 
            this.usuario = usuario;
            this.pass = pass;
            this.tipo = tipo;
        }

        public Cuenta(string usuario)
        {
            this.usuario = usuario;
        }

        public string Usuario { get => usuario; set => usuario = value; }
        public string Pass { get => pass; set => pass = value; }
        public string Tipo { get => tipo; set => tipo = value; }

        public int CompareTo(object obj)
        {
            return this.usuario.CompareTo(((Cuenta)obj).Usuario);
        }
    }
}
