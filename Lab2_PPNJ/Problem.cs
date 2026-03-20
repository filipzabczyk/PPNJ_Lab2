using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2_PPNJ
{
    internal class Problem
    {
        public int N { get; set; }
        public List<Przedmiot> Items { get; set; }
        public Problem(int n, int seed)
        {
            N = n;
            Items = new List<Przedmiot>();

            Random random = new Random(seed);

            for (int i = 0; i < n; i++)
            {
                int value = random.Next(1, 11);
                int weight = random.Next(1, 11);
                Items.Add(new Przedmiot(i, value, weight));
            }
        }
        public Wynik Solve(int capacity)
        {
            Wynik wynik = new Wynik();
            int currentWeight = 0;

            var sorted = Items.OrderByDescending(x => (double)x.Value / x.Weight).ThenByDescending(x => x.Value).ToList();
            foreach (var item in sorted)
            {
                if (currentWeight + item.Weight <= capacity)
                {
                    wynik.Items.Add(item.Index);
                    wynik.TotalValue += item.Value;
                    wynik.TotalWeight += item.Weight;
                    currentWeight += item.Weight;
                }
                if (currentWeight == capacity)
                {
                    break;
                }
            }
            wynik.Items.Sort();
            return wynik;
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var item in Items)
            {
                sb.AppendLine(item.ToString());
            }
            return sb.ToString();
        }
    }
}