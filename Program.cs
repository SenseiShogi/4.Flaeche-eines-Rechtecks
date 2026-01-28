using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fläche_eines_Rechtecks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bitte geben Sie die Breite ein:");
            double breite = double.Parse(Console.ReadLine());

            Console.WriteLine("Bitte geben Sie die Höhe ein:");
            double hoehe = double.Parse(Console.ReadLine());

            double flaeche = breite * hoehe;

            Console.WriteLine($"Die Fläche des Rechtecks ist: {flaeche}");
        }
    }
}
