using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _27feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Kérek egy egész számot: ");
            int egeszSzam = int.Parse(Console.ReadLine());
            int oszthato = egeszSzam;
            int kettesHatvany = 0;
            while (oszthato % 2 == 0)
            {
                oszthato /= 2;
                kettesHatvany++;
            }
            Console.WriteLine($"{egeszSzam} = 2^{kettesHatvany} * {oszthato}");
            Console.ReadKey();
        }
    }
}
