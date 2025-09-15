using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace házi_feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Kérek egy egész számot: ");
            int szam = int.Parse(Console.ReadLine());
            int n = szam;
            int szam1 = 0;
            while (n % 2 == 0)
            {
                n /= 2;
                szam1++;
            }
            Console.Write($"{szam} = 2^{szam1} * {n}");

            Console.ReadKey();
        }
    }
}
