using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace EXPOSICION
{
    internal class Futbolista
    {
        public string Nombre { get; set; }
        public int NumeroCamiseta { get; set; }
        public double PrecisionTiros { get; set; }

        public Futbolista(string nombre, int numeroCamiseta, double precisionTiros)
        {
            Nombre = nombre;
            NumeroCamiseta = numeroCamiseta;
            PrecisionTiros = precisionTiros;
        }


    }
}
