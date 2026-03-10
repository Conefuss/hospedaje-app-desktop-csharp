using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Gathospedaje
{
    static internal class IDReserva
    {
        static public long id = 10000;

        static public void SetID(long aux)
        {
            id = aux;
        }

        static public long GetID()
        {
          return ++id; 
        }

    }
}
