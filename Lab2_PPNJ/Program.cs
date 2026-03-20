using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("TestProject")]
[assembly: InternalsVisibleTo("WinFormsApp")]

namespace Lab2_PPNJ
{

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of items:");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the seed:");
            int seed = int.Parse(Console.ReadLine());
            Problem problem = new Problem(n, seed);
            Console.WriteLine();
            Console.WriteLine(problem);

            Console.WriteLine("Enter the capacity:");
            int capacity = int.Parse(Console.ReadLine());

            Wynik wynik = problem.Solve(capacity);

            Console.WriteLine();
            Console.WriteLine(wynik);

            Console.ReadKey();
        }
    }
}
