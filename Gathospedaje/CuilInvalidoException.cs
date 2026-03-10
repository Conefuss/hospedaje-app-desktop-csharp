using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gathospedaje
{
    internal class CuilInvalidoException:ApplicationException
    {
        
        public CuilInvalidoException():base("Cantidad de dígitos inválida del CUIL")
        {       }

        public CuilInvalidoException(string mensaje) : base(mensaje)
        { }

        public CuilInvalidoException(string mensaje, Exception e) : base(mensaje, e)
        { }



    }
}
