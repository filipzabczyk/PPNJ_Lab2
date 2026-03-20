using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_PPNJ
{
    internal class Przedmiot
    {
        public int Index { get; set; }
        public int Value { get; set; }
        public int Weight { get; set; }

        public double Ratio => (double)Value / Weight;

        public Przedmiot(int index, int value, int weight)
        {
            Index = index;
            Weight = weight;
            Value = value;
        }
        public override string ToString()
        {
            return $"no.{Index}: v:{Value} w:{Weight}";
        }
    }
}