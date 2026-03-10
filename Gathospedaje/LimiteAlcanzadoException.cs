using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gathospedaje
{
    internal class LimiteAlcanzadoException : Exception
    {
        //string mensaje = "Limite de imagenes alcanzado";

        public LimiteAlcanzadoException():base()
        { }

        public LimiteAlcanzadoException(string msg) : base(msg)
        { }

        public LimiteAlcanzadoException(string msg, Exception innerException) : base(msg, innerException)
        { }

    }
}
