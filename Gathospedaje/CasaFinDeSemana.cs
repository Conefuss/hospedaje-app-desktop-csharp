using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gathospedaje
{
    [Serializable]
    public class CasaFinDeSemana:Casa
    {

        public CasaFinDeSemana(string nombre, string direccion, int numero, bool cochera, bool pileta, bool wifi, bool servicioLimpieza, bool desayuno, bool mascotas, double valor, int capacidad, int plazoMinimo) : base(nombre, direccion, numero, cochera, pileta, wifi, servicioLimpieza, desayuno, mascotas, valor, capacidad, plazoMinimo)
        {
        }
    }
}
