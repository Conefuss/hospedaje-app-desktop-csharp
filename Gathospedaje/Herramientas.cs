using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gathospedaje
{
    [Serializable]
    internal static class Herramientas
    {
        static Cuenta log;

        static List<Cuenta> lista = new List<Cuenta>();
        public static Cuenta Log { get => log; set => log = value; }
        public static List<Cuenta> Lista { get => lista; set => lista = value; }

        static public void setLogeado(Cuenta aux)
        {
            log = aux;
        }



    }
}
