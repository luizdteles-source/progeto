using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _08_12_25
{
    public class Mercado
    {
        public string Nome { get; set; }

        public double Preço { get; set; }

        public int QuantosTem { get; set; }

        public double Total()
        {
            return Preço * QuantosTem;
        }
    }
}