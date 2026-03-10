using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gathospedaje
{
    internal class FechaNoDisponibleException:Exception
    {

        public FechaNoDisponibleException():base()
        { }

        public FechaNoDisponibleException(String msg):base(msg)
        { }

        public FechaNoDisponibleException(String msg, Exception inner) : base(msg, inner)
        { }

    }
}
