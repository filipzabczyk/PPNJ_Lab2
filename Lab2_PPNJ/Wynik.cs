using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_PPNJ
{
    internal class Wynik
    {
        public List<int> Items { get; set; } = new List<int>();
        public int TotalValue { get; set; }
        public int TotalWeight { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("items: ");
            if (Items.Count == 0)
                sb.Append("(empty)");
            else
            {
                sb.AppendLine(string.Join(" ", Items));

                sb.AppendLine($"Total Value: {TotalValue}");
                sb.AppendLine($"Total Weight: {TotalWeight}");
            }
            return sb.ToString();
        }
    }

}